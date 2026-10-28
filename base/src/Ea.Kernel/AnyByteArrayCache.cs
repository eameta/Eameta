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

using LiteDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea;

/// <summary>
/// 
/// </summary>
public sealed class AnyByteArrayCache: IDisposable
{
    private const int ExpireDays = 7;
    private static readonly TimeSpan CleanInterval = TimeSpan.FromMinutes(30);

    readonly LiteDatabase database;
    readonly ILiteCollection<ItemEntity> collection;
    private readonly Timer cleanTimer;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePath"></param>
    internal AnyByteArrayCache(string filePath)
    {
        var connectionString = new ConnectionString
        {
            Filename = filePath, // 数据库路径
            InitialSize = 25 * 1024 * 1024 // 预分配25MB文件，避免频繁扩容
        };

        database = new LiteDatabase(connectionString);

        collection = database.GetCollection<ItemEntity>("Items");

        // 创建索引（提升查询/写入性能）
        collection.EnsureIndex(x => x.Id); // 主键索引（必加）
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
    /// <param name="id"></param>
    /// <param name="data"></param>
    /// <returns></returns>
    public bool TryGet(string id, out byte[] data)
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        try
        {
            data = collection.FindById(id)?.Data;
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

        return Task.FromResult(collection.FindById(id)?.Data);
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="id"></param>
    /// <param name="data"></param>
    public void Save(string id, byte[] data)
    {
        // Upsert：存在则更新，不存在则插入（原子操作）
        collection.Upsert(new ItemEntity
        {
            Id = id,
            Data = data,
            UpdateTime = DateTime.UtcNow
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
        // 删除
        collection.Delete(id);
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

        // 主键在 Bson 文档中的字段名固定为 _id（BsonId 约定），这里直接用 Bson 表达式，避免 Linq 字段名映射的歧义
        collection.DeleteMany(Query.StartsWith("_id", prefix));
    }

    /// <summary>
    /// 
    /// </summary>
    public class ItemEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public string Id { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        public byte[] Data { get; set; } = Array.Empty<byte>();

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
