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

using Ea.Data;
using LiteDB;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Meta;

/// <summary>
/// 
/// </summary>
internal sealed class MetaItemContentCache: IDisposable
{
    readonly LiteDatabase database;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePath"></param>
    internal MetaItemContentCache(string filePath)
    {
        var connectionString = new ConnectionString
        {
            Filename = filePath, // 数据库路径
            InitialSize = 25 * 1024 * 1024 // 预分配25MB文件，避免频繁扩容
        };

        database = new LiteDatabase(connectionString);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private ILiteCollection<MetaItemEntity> GetCollection()
    {
        var collection = database.GetCollection<MetaItemEntity>("Data");

        // 创建索引（提升查询/写入性能）
        collection.EnsureIndex(x => x.Path); // 主键索引（必加）

        return collection;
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
            var collection = GetCollection();
            var entity = collection.FindById(BuildPath(path, lcid));

            if (entity == null || version != entity.Version)
            {
                data = null;
                return false;
            }

            data = entity.Data;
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

        var collection = GetCollection();
        var entity = collection.FindById(BuildPath(path, lcid));
        string data = entity?.Data;

        if (data == null || version != entity?.Version)
        {
            return Task.FromResult((string)null);
        }

        return Task.FromResult(data);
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
        var collection = GetCollection();
        // Upsert：存在则更新，不存在则插入（原子操作）
        collection.Upsert(new MetaItemEntity
        {
            Path = BuildPath(path, lcid),
            Lcid = lcid,
            Data = data,
            Version = version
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
        var collection = GetCollection();
        // 删除
        collection.Delete(BuildPath(path, lcid));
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
    /// 
    /// </summary>
    public class MetaItemEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public string Path { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Lcid { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        public string Data { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public long Version { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        database?.Dispose();
    }
}
