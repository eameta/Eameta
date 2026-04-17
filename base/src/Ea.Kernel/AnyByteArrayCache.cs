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
    readonly LiteDatabase database;
    readonly ILiteCollection<ItemEntity> collection;
    // 优化：加“节流”逻辑，1分钟内仅执行一次清理
    private static DateTime _lastCleanTime = DateTime.MinValue;
    private static readonly object _cleanLock = new object();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="filePath"></param>
    internal AnyByteArrayCache(string filePath)
    {
        var connectionString = new ConnectionString
        {
            Filename = filePath, // 数据库路径
            InitialSize = 100 * 1024 * 1024 // 预分配100MB文件，避免频繁扩容
        };

        database = new LiteDatabase(connectionString);

        collection = database.GetCollection<ItemEntity>("Items");

        // 创建索引（提升查询/写入性能）
        collection.EnsureIndex(x => x.Id); // 主键索引（必加）
        collection.EnsureIndex(x => x.UpdateTime); // 过期清理索引
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="expireDays"></param>
    /// <returns></returns>
    public async Task CleanExpiredDataAsync(int expireDays = 7)
    {
        lock (_cleanLock)
        {
            // 1分钟内已执行过，直接返回
            if (DateTime.Now - _lastCleanTime < TimeSpan.FromMinutes(1))
            {
                return;
            }
            _lastCleanTime = DateTime.Now;
        }

        DateTime limit = DateTime.UtcNow.AddDays(-expireDays);
        await Task.Run(() =>
        {
            // 删除7天前的过期数据
            collection.DeleteMany(x => x.UpdateTime < limit);
        }).ConfigureAwait(false);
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
            // 同步等待异步操作完成（无死锁风险：LiteDB操作无同步上下文依赖）
            byte[] result = TryGetAsync(id, CancellationToken.None).GetAwaiter().GetResult();

            data = result;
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
    public async Task<byte[]?> TryGetAsync(string id, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        var entity = await Task.Run(() => collection.FindById(id)).ConfigureAwait(false);
        byte[] data = entity?.Data;

        if (data == null)
        {
            return null;
        }

        return data;
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="id"></param>
    /// <param name="data"></param>
    public void Save(string id, byte[] data)
    {
        SaveAsync(id, data).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="id"></param>
    /// <param name="data"></param>
    public async Task SaveAsync(string id, byte[] data)
    {
        await Task.Run(() =>
        {
            // Upsert：存在则更新，不存在则插入（原子操作）
            collection.Upsert(new ItemEntity
            {
                Id = id,
                Data = data,
                UpdateTime = DateTime.UtcNow
            });
        }).ConfigureAwait(false);

        // 定期清理过期数据
        _ = CleanExpiredDataAsync();
    }

    /// <summary>
    /// 删除
    /// </summary>
    /// <param name="id"></param>
    public void Delete(string id)
    {
        DeleteAsync(id).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="id"></param>
    public async Task DeleteAsync(string id)
    {
        await Task.Run(() =>
        {
            // 删除
            collection.Delete(id);
        }).ConfigureAwait(false);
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
        database?.Dispose();
    }
}
