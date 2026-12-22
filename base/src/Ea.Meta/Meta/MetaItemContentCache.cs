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

using Ea.Sqlite;
using System;
using System.Data.SQLite;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Meta;

/// <summary>
/// 元数据内容缓存（基于 SQLite 的键值存储，键为“路径 + 界面语言”）
/// </summary>
internal sealed class MetaItemContentCache: IDisposable
{
    private const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS Data (
    Path    TEXT    NOT NULL PRIMARY KEY,
    Lcid    INTEGER NOT NULL,
    Data    TEXT,
    Version INTEGER NOT NULL
);";

    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    readonly SqliteCacheDatabase database;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePath"></param>
    internal MetaItemContentCache(string filePath)
    {
        database = new SqliteCacheDatabase(filePath);

        // 建表只在构造时执行一次（原实现每次读写都 EnsureIndex，等于每次操作都参与元数据写入）
        database.EnsureSchema(CreateTableSql);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    /// <returns></returns>
    private static string BuildPath(string path, int lcid)
    {
        if (lcid == 0)
        {
            return path;
        }
        else
        {
            return $"{path}#{lcid}";
        }
    }

    /// <summary>
    /// 尝试获取
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    /// <param name="version"></param>
    /// <param name="data"></param>
    /// <returns></returns>
    public bool TryGet(string path, int lcid, long version, out string data)
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        try
        {
            data = FindData(path, lcid, version);
            return data != null;
        }
        catch (Exception)
        {
            // 兼容原逻辑，返回null+false
            data = null;
            return false;
        }
    }

    /// <summary>
    /// 尝试获取
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    /// <param name="version"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
#pragma warning disable CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    public Task<string?> TryGetAsync(string path, int lcid, long version, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        return Task.FromResult(FindData(path, lcid, version));
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    /// <param name="data"></param>
    /// <param name="version"></param>
    public void Save(string path, int lcid, string data, long version)
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        string key = BuildPath(path, lcid);

        // Upsert：存在则更新，不存在则插入（单条语句原子完成）。
        // 缓存可重建：结构缺失时自愈重建表并重试一次，仍失败则降级（写缓存失败不应影响业务）。
        ExecuteWithSelfHealing(nameof(Save), () =>
        {
            database.Execute(connection =>
            {
                using SQLiteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Data (Path, Lcid, Data, Version) VALUES (@path, @lcid, @data, @version)
ON CONFLICT(Path) DO UPDATE SET Lcid = excluded.Lcid, Data = excluded.Data, Version = excluded.Version;";
                SqliteCacheDatabase.AddParameter(command, "@path", key);
                SqliteCacheDatabase.AddParameter(command, "@lcid", lcid);
                SqliteCacheDatabase.AddParameter(command, "@data", data);
                SqliteCacheDatabase.AddParameter(command, "@version", version);
                command.ExecuteNonQuery();
            });
            return true;
        }, false);
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    /// <param name="data"></param>
    /// <param name="version"></param>
    public Task SaveAsync(string path, int lcid, string data, long version)
    {
        Save(path, lcid, data, version);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 删除
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    public void Delete(string path, int lcid)
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        string key = BuildPath(path, lcid);

        ExecuteWithSelfHealing(nameof(Delete), () =>
        {
            database.Execute(connection =>
            {
                using SQLiteCommand command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Data WHERE Path = @path;";
                SqliteCacheDatabase.AddParameter(command, "@path", key);
                command.ExecuteNonQuery();
            });
            return true;
        }, false);
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    public Task DeleteAsync(string path, int lcid)
    {
        Delete(path, lcid);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 按“路径 + 语言”读取数据，版本不一致时视为未命中
    /// </summary>
    /// <param name="path"></param>
    /// <param name="lcid"></param>
    /// <param name="version"></param>
    /// <returns></returns>
    private string FindData(string path, int lcid, long version)
    {
        string key = BuildPath(path, lcid);

        return ExecuteWithSelfHealing(nameof(FindData), () => database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Data, Version FROM Data WHERE Path = @path;";
            SqliteCacheDatabase.AddParameter(command, "@path", key);

            using SQLiteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            string data = reader.IsDBNull(0) ? null : reader.GetString(0);
            long actualVersion = reader.IsDBNull(1) ? 0 : reader.GetInt64(1);
            return data != null && version == actualVersion ? data : null;
        }), null);
    }

    /// <summary>
    /// 执行缓存操作：缓存库结构缺失/损坏时重建表并重试一次；仍失败则降级返回 failureValue（不向业务抛出）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="operation">操作名称（用于日志）</param>
    /// <param name="action">缓存操作</param>
    /// <param name="failureValue">降级时返回的值</param>
    /// <returns></returns>
    private T ExecuteWithSelfHealing<T>(string operation, Func<T> action, T failureValue)
    {
        try
        {
            return action();
        }
        catch (SQLiteException ex) when (IsSchemaMissingOrDamaged(ex))
        {
            // 缓存库文件被删除/替换（如纪元目录清理）后，重新打开会得到空库；此时补建表再重试一次
            Logger.Warn($"Meta item content cache schema missing or damaged, try to rebuild. Database: {database.FilePath}.", ex);

            try
            {
                database.EnsureSchema(CreateTableSql);
            }
            catch (Exception rebuildException)
            {
                Logger.Warn($"Fail to rebuild meta item content cache schema, bypass cache. Operation: {operation}. Database: {database.FilePath}.", rebuildException);
                return failureValue;
            }

            try
            {
                return action();
            }
            catch (Exception retryException)
            {
                Logger.Warn($"Fail to access meta item content cache after rebuilding schema, bypass cache. Operation: {operation}. Database: {database.FilePath}.", retryException);
                return failureValue;
            }
        }
        catch (Exception ex)
        {
            Logger.Warn($"Fail to access meta item content cache, bypass cache. Operation: {operation}. Database: {database.FilePath}.", ex);
            return failureValue;
        }
    }

    /// <summary>
    /// 是否为“缓存库结构缺失或损坏”类异常（可重建表后重试一次）
    /// </summary>
    /// <param name="exception"></param>
    /// <returns></returns>
    private static bool IsSchemaMissingOrDamaged(SQLiteException exception)
    {
        if (exception == null)
        {
            return false;
        }

        switch (exception.ResultCode)
        {
            case SQLiteErrorCode.Corrupt:
            case SQLiteErrorCode.NotADb:
            case SQLiteErrorCode.Schema:
            case SQLiteErrorCode.Format:
                return true;
        }

        // 部分环境会把扩展错误码放进 ResultCode，这里按基础错误码（低 8 位）兜底
        switch (exception.ErrorCode & 0xFF)
        {
            case 11: // SQLITE_CORRUPT
            case 17: // SQLITE_SCHEMA
            case 24: // SQLITE_FORMAT
            case 26: // SQLITE_NOTADB
                return true;
        }

        // “no such table: Data” 的 ResultCode 是 SQLiteErrorCode.Error（SQL logic error），只能按消息识别
        return exception.Message != null
            && exception.Message.IndexOf("no such table", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        database?.Dispose();
    }
}
