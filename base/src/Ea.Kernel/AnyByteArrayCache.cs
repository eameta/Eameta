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

namespace Ea;

/// <summary>
/// 任意字节数组缓存（基于 SQLite 的键值存储）
/// </summary>
public sealed class AnyByteArrayCache: IDisposable
{
    private const int ExpireDays = 7;
    private static readonly TimeSpan CleanInterval = TimeSpan.FromMinutes(30);

    private const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS Items (
    Id         TEXT    NOT NULL PRIMARY KEY,
    Data       BLOB,
    UpdateTime INTEGER NOT NULL
);";

    private const string CreateUpdateTimeIndexSql = "CREATE INDEX IF NOT EXISTS IX_Items_UpdateTime ON Items(UpdateTime);";

    readonly SqliteCacheDatabase database;
    private readonly Timer cleanTimer;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePath"></param>
    internal AnyByteArrayCache(string filePath)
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
                command.CommandText = "DELETE FROM Items WHERE UpdateTime < @limit;";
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
    /// <param name="id"></param>
    /// <param name="data"></param>
    /// <returns></returns>
    public bool TryGet(string id, out byte[] data)
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        try
        {
            data = FindData(id);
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
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
#pragma warning disable CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    public Task<byte[]?> TryGetAsync(string id, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        return Task.FromResult(FindData(id));
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="id"></param>
    /// <param name="data"></param>
    public void Save(string id, byte[] data)
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        long updateTime = SqliteCacheDatabase.ToTicks(DateTime.UtcNow);

        // Upsert：存在则更新，不存在则插入（单条语句原子完成）
        database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Items (Id, Data, UpdateTime) VALUES (@id, @data, @updateTime)
ON CONFLICT(Id) DO UPDATE SET Data = excluded.Data, UpdateTime = excluded.UpdateTime;";
            SqliteCacheDatabase.AddParameter(command, "@id", id);
            SqliteCacheDatabase.AddParameter(command, "@data", data);
            SqliteCacheDatabase.AddParameter(command, "@updateTime", updateTime);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="id"></param>
    /// <param name="data"></param>
    public Task SaveAsync(string id, byte[] data)
    {
        Save(id, data);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 删除
    /// </summary>
    /// <param name="id"></param>
    public void Delete(string id)
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Items WHERE Id = @id;";
            SqliteCacheDatabase.AddParameter(command, "@id", id);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="id"></param>
    public Task DeleteAsync(string id)
    {
        Delete(id);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 按键前缀删除（键不规则、无法逐一枚举时的批量清理）
    /// </summary>
    /// <param name="prefix"></param>
    internal void DeleteByPrefix(string prefix)
    {
        ArgumentValidation.CheckEmpty(nameof(prefix), prefix);

        // 用 substr 做精确前缀匹配：LIKE 会把 % 与 _ 当通配符，且对 ASCII 大小写不敏感
        database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Items WHERE substr(Id, 1, length(@prefix)) = @prefix;";
            SqliteCacheDatabase.AddParameter(command, "@prefix", prefix);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>
    /// 按主键读取数据
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private byte[] FindData(string id)
    {
        return database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Data FROM Items WHERE Id = @id;";
            SqliteCacheDatabase.AddParameter(command, "@id", id);
            return command.ExecuteScalar() as byte[];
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
