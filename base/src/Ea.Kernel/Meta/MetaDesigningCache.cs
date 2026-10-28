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
internal sealed class MetaDesigningCache: IDisposable
{
    private const int ExpireDays = 30;
    private static readonly TimeSpan CleanInterval = TimeSpan.FromMinutes(30);

    readonly LiteDatabase database;
    readonly ILiteCollection<MetaItemEntity> collection;
    private readonly Timer cleanTimer;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePath"></param>
    internal MetaDesigningCache(string filePath)
    {
        var connectionString = new ConnectionString
        {
            Filename = filePath, // 数据库路径
            InitialSize = 25 * 1024 * 1024 // 预分配25MB文件，避免频繁扩容
        };

        database = new LiteDatabase(connectionString);

        collection = database.GetCollection<MetaItemEntity>("Data");

        // 创建索引（提升查询/写入性能）
        collection.EnsureIndex(x => x.Path); // 主键索引（必加）
        collection.EnsureIndex(x => x.UpdateTime); // 过期清理索引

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
            DateTime limit = DateTime.UtcNow.AddDays(-expireDays);
            collection.DeleteMany(x => x.UpdateTime < limit);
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
            data = collection.FindById(path)?.Data;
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

        return Task.FromResult(collection.FindById(path)?.Data);
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="path"></param>
    /// <param name="data"></param>
    public void Save(string path, string data)
    {
        // Upsert：存在则更新，不存在则插入（原子操作）
        collection.Upsert(new MetaItemEntity
        {
            Path = path,
            Data = data,
            UpdateTime = DateTime.UtcNow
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
        // 删除
        collection.Delete(path);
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
        /// 数据
        /// </summary>
        public string Data { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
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
