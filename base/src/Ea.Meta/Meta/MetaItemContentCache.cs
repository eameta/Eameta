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

        // Upsert：存在则更新，不存在则插入（单条语句原子完成）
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

        database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Data WHERE Path = @path;";
            SqliteCacheDatabase.AddParameter(command, "@path", key);
            command.ExecuteNonQuery();
        });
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

        return database.Execute(connection =>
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
        });
    }

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        database?.Dispose();
    }
}
