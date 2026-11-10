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
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Meta;

/// <summary>
/// 设计时元数据缓存（基于 SQLite 的键值存储）
/// </summary>
internal sealed class MetaDesigningCache: IDisposable
{
    private const int ExpireDays = 30;
    private static readonly TimeSpan CleanInterval = TimeSpan.FromMinutes(30);

    private const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS Data (
    Path       TEXT    NOT NULL PRIMARY KEY,
    Data       TEXT,
    UpdateTime INTEGER NOT NULL
);";

    private const string CreateUpdateTimeIndexSql = "CREATE INDEX IF NOT EXISTS IX_Data_UpdateTime ON Data(UpdateTime);";

    readonly SqliteCacheDatabase database;
    private readonly Timer cleanTimer;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePath"></param>
    internal MetaDesigningCache(string filePath)
    {
        database = new SqliteCacheDatabase(filePath);

        // 创建表及索引（主键索引由 PRIMARY KEY 覆盖）
        database.EnsureSchema(CreateTableSql, CreateUpdateTimeIndexSql);

        // 后台定时清理过期数据（替代原先每次 Save 触发的 fire-and-forget 清理）
        cleanTimer = new Timer(_ => CleanExpiredData(), null, CleanInterval, CleanInterval);
    }

    /// <summary>
    /// 清理过期数据（同步；由后台定时器触发，也可手动调用）
    /// </summary>
    /// <param name="expireDays"></param>
    public void CleanExpiredData(int expireDays = ExpireDays)
    {
        try
        {
            // 删除过期数据
            long limit = SqliteCacheDatabase.ToTicks(DateTime.UtcNow.AddDays(-expireDays));
            database.Execute(connection =>
            {
                using SQLiteCommand command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Data WHERE UpdateTime < @limit;";
                SqliteCacheDatabase.AddParameter(command, "@limit", limit);
                command.ExecuteNonQuery();
            });
        }
        catch (Exception)
        {
            // 后台清理失败不影响主流程
        }
    }

    /// <summary>
    /// 清理过期数据
    /// </summary>
    /// <param name="expireDays"></param>
    /// <returns></returns>
    public Task CleanExpiredDataAsync(int expireDays = ExpireDays)
    {
        CleanExpiredData(expireDays);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 尝试获取
    /// </summary>
    /// <param name="path"></param>
    /// <param name="data"></param>
    /// <returns></returns>
    public bool TryGet(string path, out string data)
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        try
        {
            data = FindData(path);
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
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
#pragma warning disable CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    public Task<string?> TryGetAsync(string path, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        return Task.FromResult(FindData(path));
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="path"></param>
    /// <param name="data"></param>
    public void Save(string path, string data)
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        long updateTime = SqliteCacheDatabase.ToTicks(DateTime.UtcNow);

        // Upsert：存在则更新，不存在则插入（单条语句原子完成）
        database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Data (Path, Data, UpdateTime) VALUES (@path, @data, @updateTime)
ON CONFLICT(Path) DO UPDATE SET Data = excluded.Data, UpdateTime = excluded.UpdateTime;";
            SqliteCacheDatabase.AddParameter(command, "@path", path);
            SqliteCacheDatabase.AddParameter(command, "@data", data);
            SqliteCacheDatabase.AddParameter(command, "@updateTime", updateTime);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="path"></param>
    /// <param name="data"></param>
    public Task SaveAsync(string path, string data)
    {
        Save(path, data);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 删除
    /// </summary>
    /// <param name="path"></param>
    public void Delete(string path)
    {
        ArgumentValidation.CheckEmpty(nameof(path), path);

        database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Data WHERE Path = @path;";
            SqliteCacheDatabase.AddParameter(command, "@path", path);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="path"></param>
    public Task DeleteAsync(string path)
    {
        Delete(path);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 按主键读取数据
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    private string FindData(string path)
    {
        return database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Data FROM Data WHERE Path = @path;";
            SqliteCacheDatabase.AddParameter(command, "@path", path);
            return command.ExecuteScalar() as string;
        });
    }

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        cleanTimer?.Dispose();
        database?.Dispose();
    }
}
