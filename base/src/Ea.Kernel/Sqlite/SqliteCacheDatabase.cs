// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using System.Threading;

namespace Ea.Sqlite;

/// <summary>
/// SQLite 缓存数据库：统一负责连接、PRAGMA 设置、幂等建表、忙等重试与事务。
/// </summary>
/// <remarks>
/// <para>
/// 本类是平台内所有文件型缓存（原 LiteDB 实现）的公共底座。与 LiteDB 的关键差异，也正是替换原因：
/// </para>
/// <list type="number">
/// <item>WAL 模式下读写并发、写写由 busy_timeout 排队；不会再像 LiteDB 那样整个文件由一个进程独占写锁，
/// 第二个进程打开直接抛 IOException（原实现只能退化成 <c>xxx_{ProcessId}.ldb</c>，多进程场景缓存共享失效）。</item>
/// <item>每次操作使用池化短连接，执行完立即释放，不长期持有文件句柄。</item>
/// <item>建表/建索引只在构造时执行一次；原实现在每次 GetCollection 里都调用 EnsureIndex，
/// 等于每个读写操作都参与元数据写入，是写锁竞争（表现为“卡死”）的主要来源。</item>
/// </list>
/// <para>
/// 线程安全：<see cref="SQLiteConnection"/> 不是线程安全的，本类不共享任何连接，
/// 所有方法内部各自 <see cref="Open"/> 一个连接并在结束时释放（由 System.Data.SQLite 的连接池复用底层句柄）。
/// </para>
/// </remarks>
public sealed class SqliteCacheDatabase : IDisposable
{
    /// <summary>
    /// 忙等超时（毫秒）：写锁被其它连接/进程占用时，底层的等待上限
    /// </summary>
    private const int BusyTimeoutMilliseconds = 10000;

    /// <summary>
    /// 命令超时（秒）
    /// </summary>
    private const int CommandTimeoutSeconds = 30;

    /// <summary>
    /// 遇到 SQLITE_BUSY / SQLITE_LOCKED 时的最大尝试次数（含首次）
    /// </summary>
    private const int MaxAttempts = 3;

    /// <summary>
    /// 页缓存大小（页数）
    /// </summary>
    private const int CacheSizePages = 2000;

    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private readonly string connectionString;

    /// <summary>
    /// 创建（或打开已有的）SQLite 缓存数据库，并确保日志模式为 WAL
    /// </summary>
    /// <param name="filePath">数据库文件路径</param>
    public SqliteCacheDatabase(string filePath)
    {
        ArgumentValidation.CheckEmpty(nameof(filePath), filePath);

        FilePath = Path.GetFullPath(filePath);

        string directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        connectionString = new SQLiteConnectionStringBuilder
        {
            DataSource = FilePath,
            FailIfMissing = false,
            Pooling = true,
            CacheSize = CacheSizePages,
            DefaultTimeout = CommandTimeoutSeconds,
        }.ToString();

        EnsureJournalMode();
    }

    /// <summary>
    /// 数据库文件的全路径
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// 打开一个连接（连接池复用；调用方负责释放，禁止跨线程共享同一连接）
    /// </summary>
    /// <returns></returns>
    public SQLiteConnection Open()
    {
        SQLiteConnection connection = new SQLiteConnection(connectionString);
        connection.Open();
        try
        {
            using SQLiteCommand command = connection.CreateCommand();
            // synchronous 是连接级设置，必须每个连接都设；busy_timeout 亦按连接生效
            command.CommandText = $"PRAGMA synchronous=NORMAL; PRAGMA busy_timeout={BusyTimeoutMilliseconds};";
            command.ExecuteNonQuery();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    /// <summary>
    /// 幂等执行架构语句（CREATE TABLE IF NOT EXISTS / CREATE INDEX IF NOT EXISTS 等）
    /// </summary>
    /// <param name="statements"></param>
    public void EnsureSchema(params string[] statements)
    {
        if (statements == null || statements.Length == 0)
        {
            return;
        }

        Execute(connection =>
        {
            foreach (string statement in statements)
            {
                if (string.IsNullOrWhiteSpace(statement))
                {
                    continue;
                }

                using SQLiteCommand command = connection.CreateCommand();
                command.CommandText = statement;
                command.ExecuteNonQuery();
            }
        });
    }

    /// <summary>
    /// 执行指令（依赖返回值时使用），遇到忙/锁定会退避重试
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="func"></param>
    /// <returns></returns>
    public T Execute<T>(Func<SQLiteConnection, T> func)
    {
        ArgumentValidation.CheckNull(nameof(func), func);

        int attempt = 0;
        while (true)
        {
            attempt++;
            try
            {
                using SQLiteConnection connection = Open();
                return func(connection);
            }
            catch (SQLiteException ex) when (attempt < MaxAttempts && IsBusy(ex))
            {
                // 指数退避：100ms、300ms
                int delay = 100 * (int) Math.Pow(3, attempt - 1);
                Logger.Warn($"SQLite is busy, retry {attempt}/{MaxAttempts - 1} after {delay} ms. Database: {FilePath}.", ex);
                Thread.Sleep(delay);
            }
        }
    }

    /// <summary>
    /// 执行指令（无需返回值时使用），遇到忙/锁定会退避重试
    /// </summary>
    /// <param name="action"></param>
    public void Execute(Action<SQLiteConnection> action)
    {
        ArgumentValidation.CheckNull(nameof(action), action);

        Execute<object>(connection =>
        {
            action(connection);
            return null;
        });
    }

    /// <summary>
    /// 在事务中执行指令（BEGIN IMMEDIATE：先取写锁再执行，避免读锁升级为写锁时的死等）
    /// </summary>
    /// <param name="action"></param>
    public void ExecuteInTransaction(Action<SQLiteConnection, SQLiteTransaction> action)
    {
        ArgumentValidation.CheckNull(nameof(action), action);

        Execute(connection =>
        {
            using SQLiteTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable, false);
            try
            {
                action(connection, transaction);
                transaction.Commit();
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch (SQLiteException)
                {
                    // 回滚失败（连接已断等）时保持原始异常
                }

                throw;
            }

            return true;
        });
    }

    /// <summary>
    /// 是否为“数据库忙/被锁定”类异常（可重试）
    /// </summary>
    /// <param name="exception"></param>
    /// <returns></returns>
    public static bool IsBusy(SQLiteException exception)
    {
        if (exception == null)
        {
            return false;
        }

        if (exception.ResultCode == SQLiteErrorCode.Busy || exception.ResultCode == SQLiteErrorCode.Locked)
        {
            return true;
        }

        // ErrorCode 为扩展错误码的低 8 位（5=SQLITE_BUSY，6=SQLITE_LOCKED）
        return exception.ErrorCode == 5 || exception.ErrorCode == 6;
    }

    /// <summary>
    /// 追加参数（null 转 DBNull）
    /// </summary>
    /// <param name="command"></param>
    /// <param name="name"></param>
    /// <param name="value"></param>
    public static void AddParameter(SQLiteCommand command, string name, object value)
    {
        ArgumentValidation.CheckNull(nameof(command), command);
        ArgumentValidation.CheckEmpty(nameof(name), name);

        command.Parameters.AddWithValue(name, value ?? DBNull.Value);
    }

    #region 时间与偏移的存储映射

    /*
     * 存储约定：
     * 1. DateTime 一律按 UTC Ticks（Int64）存放，读回为 Kind=Utc 的 DateTime；
     * 2. DateTimeOffset 拆成两列：绝对时间 Ticks（Int64，用于比较与索引）+ 时区偏移分钟（Int32，用于无损还原）。
     *    不直接使用 DateTimeOffset.UtcTicks：当“墙钟时间接近上限 + 正偏移”时它会抛异常，
     *    而墙钟 Ticks - 偏移 Ticks 的 long 运算不会溢出。
     */

    /// <summary>
    /// DateTime → UTC Ticks
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static long ToTicks(DateTime value)
    {
        return value.ToUniversalTime().Ticks;
    }

    /// <summary>
    /// UTC Ticks → DateTime
    /// </summary>
    /// <param name="ticks"></param>
    /// <returns></returns>
    public static DateTime FromTicks(long ticks)
    {
        return new DateTime(ticks, DateTimeKind.Utc);
    }

    /// <summary>
    /// DateTimeOffset → 绝对时间 Ticks（墙钟 Ticks - 偏移 Ticks）
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static long ToAbsoluteTicks(DateTimeOffset value)
    {
        return value.Ticks - value.Offset.Ticks;
    }

    /// <summary>
    /// DateTimeOffset → 时区偏移分钟
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static int ToOffsetMinutes(DateTimeOffset value)
    {
        return (int) value.Offset.TotalMinutes;
    }

    /// <summary>
    /// 绝对时间 Ticks + 偏移分钟 → DateTimeOffset（无损还原）
    /// </summary>
    /// <param name="absoluteTicks"></param>
    /// <param name="offsetMinutes"></param>
    /// <returns></returns>
    public static DateTimeOffset FromAbsoluteTicks(long absoluteTicks, int offsetMinutes)
    {
        TimeSpan offset = TimeSpan.FromMinutes(offsetMinutes);
        return new DateTimeOffset(absoluteTicks + offset.Ticks, offset);
    }

    #endregion

    /// <summary>
    /// 释放：清理该连接串的连接池，避免池中长期持有数据库文件句柄
    /// （纪元切换时平台会整体删除 EraConfigDirectory，句柄未释放会导致删除失败）
    /// </summary>
    public void Dispose()
    {
        try
        {
            using SQLiteConnection connection = new SQLiteConnection(connectionString);
            SQLiteConnection.ClearPool(connection);
        }
        catch (Exception ex)
        {
            Logger.Warn($"Fail to clear SQLite connection pool. Database: {FilePath}.", ex);
        }
    }

    /// <summary>
    /// 确保日志模式为 WAL（不可用时退化为 DELETE，不让平台因此起不来）
    /// </summary>
    private void EnsureJournalMode()
    {
        try
        {
            Execute(connection =>
            {
                using SQLiteCommand command = connection.CreateCommand();
                command.CommandText = "PRAGMA journal_mode=WAL;";
                string mode = command.ExecuteScalar() as string;
                if (string.Equals(mode, "wal", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                // 网络盘等场景不支持 WAL：退回回滚日志，功能不变（并发度降低）
                Logger.Warn($"Unable to enable WAL journal mode (actual: {mode ?? "<null>"}), fallback to DELETE. Database: {FilePath}.");
                command.CommandText = "PRAGMA journal_mode=DELETE;";
                command.ExecuteScalar();
                return true;
            });
        }
        catch (Exception ex)
        {
            Logger.Warn($"Fail to set journal mode. Database: {FilePath}.", ex);
        }
    }
}
