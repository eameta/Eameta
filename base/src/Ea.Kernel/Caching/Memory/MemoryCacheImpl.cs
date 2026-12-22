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

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Ea.Caching.Memory
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class MemoryCacheImpl
    {
        private readonly IMemoryCache memoryCache;
        private readonly int latestCount;
        private readonly ConcurrentDictionary<string, CancellationTokenSource> tagTokenSources;
        // 记录最近添加的缓存项
        private readonly ConcurrentQueue<CacheItemInfo> latests;
        private readonly object syncLock = new object();
        private readonly object consistencyLock = new object();
        private bool needsCompaction = false;
        private long epoch;

        /// <summary>
        /// 
        /// </summary>
        public MemoryCacheImpl(): this(20 * 1024 * 1024, 100)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sizeLimitInBytes">缓存容量上限（字节）</param>
        /// <param name="latestCount">保留的最近缓存项数量</param>
        public MemoryCacheImpl(int sizeLimitInBytes, int latestCount)
        {
            this.latestCount = latestCount;
            var services = new ServiceCollection();
            services.AddMemoryCache(options =>
            {
                options.SizeLimit = sizeLimitInBytes;
            });
            var serviceProvider = services.BuildServiceProvider();
            memoryCache = serviceProvider.GetRequiredService<IMemoryCache>();
            tagTokenSources = new ConcurrentDictionary<string, CancellationTokenSource>();
            latests = new();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public object Get(string key)
        {
            return memoryCache.Get(key);
        }

        /// <summary>
        /// 当前清理纪元。任何删除、按标签删除、清空、容量回收都会推进它。
        /// </summary>
        public long Epoch
        {
            get { return Interlocked.Read(ref epoch); }
        }

        /// <summary>
        /// 读取缓存，并返回读取时记录的清理纪元（未命中时同样返回）。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="epoch"></param>
        /// <returns></returns>
        public bool TryGet(string key, out byte[] data, out long epoch)
        {
            // 先记录纪元再读取，保证“纪元变化”能覆盖读取之后的任何清理
            epoch = this.Epoch;
            data = memoryCache.Get(key) as byte[];
            return data != null;
        }

        /// <summary>
        /// 推进清理纪元。
        /// </summary>
        private void AdvanceEpoch()
        {
            Interlocked.Increment(ref epoch);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        public void Remove(string key)
        {
            lock (consistencyLock)
            {
                // 即使该 key 不存在，也记为一次清理，阻止“读取之后”的旧写回
                AdvanceEpoch();
                memoryCache.Remove(key);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="valueLength"></param>
        /// <param name="tags"></param>
        /// <param name="expiration"></param>
        public void Set(string key, object value, int valueLength, IEnumerable<string> tags, TimeSpan? expiration = null)
        {
            lock (consistencyLock)
            {
                SetCore(key, value, valueLength, tags, expiration);
            }
        }

        /// <summary>
        /// 写回缓存，并校验读取之后是否发生过清理。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="valueLength"></param>
        /// <param name="tags"></param>
        /// <param name="expiration"></param>
        /// <param name="readEpoch">读取时记录的清理纪元；为 null 表示不做校验</param>
        /// <returns>是否真正写入</returns>
        public bool Set(string key, object value, int valueLength, IEnumerable<string> tags, TimeSpan? expiration, long? readEpoch)
        {
            lock (consistencyLock)
            {
                if (readEpoch.HasValue)
                {
                    // 读取之后发生过任何清理：这次读到/算出的值可能已陈旧，丢弃写入
                    if (readEpoch.Value != Epoch)
                    {
                        AddLog(key, "epoch changed");
                        return false;
                    }

                    // 读取时该 key 未命中；现在已存在，说明其他线程已经写入了更新的值
                    if (memoryCache.TryGetValue(key, out _))
                    {
                        AddLog(key, "key already set");
                        return false;
                    }
                }

                SetCore(key, value, valueLength, tags, expiration);
                return true;
            }
        }

        /// <summary>
        /// 记录被丢弃的缓存写入（排查用）。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="reason"></param>
        private static void AddLog(string key, string reason)
        {
            try
            {
                Log.GetLogger(typeof(MemoryCacheImpl)).DebugFormat(
                    "Discard cache write for {0}: {1}.", key, reason);
            }
            catch
            {
                // 日志失败不能影响缓存主流程
            }
        }

        /// <summary>
        /// 实际写入缓存项。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="valueLength"></param>
        /// <param name="tags"></param>
        /// <param name="expiration"></param>
        private void SetCore(string key, object value, int valueLength, IEnumerable<string> tags, TimeSpan? expiration)
        {
            var options = new MemoryCacheEntryOptions()
            {
                Priority = CacheItemPriority.High,
                Size = valueLength
            };
            options.RegisterPostEvictionCallback(PostEvictionCallback);

            if (tags != null)
            {
                foreach (var tag in tags)
                {
                    // 使用 GetOrAdd 方法，这是一个原子操作，确保每个标签只创建一次 TokenSource
                    CancellationTokenSource cts = tagTokenSources.GetOrAdd(tag, _ => new CancellationTokenSource());
                    options.AddExpirationToken(new CancellationChangeToken(cts.Token));
                }
            }

            if (expiration.HasValue)
            {
                options.SetAbsoluteExpiration(expiration.Value);
            }

            memoryCache.Set(key, value, options);
            latests.Enqueue(new CacheItemInfo(key, valueLength, tags, DateTimeUtil.PreciseNow()));
            if (latests.Count > latestCount)
            {
                latests.TryDequeue(out _);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="reason"></param>
        /// <param name="state"></param>
        private void PostEvictionCallback(object key, object value, EvictionReason reason, object state)
        {
            // 任何移除（容量回收、过期、手工移除）都视为一次清理
            AdvanceEpoch();

            // 当有条目因容量被移除时，标记需要压缩
            if (reason == EvictionReason.Capacity)
            {
                lock (syncLock)
                {
                    needsCompaction = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        public void InvalidateTag(string tag)
        {
            lock (consistencyLock)
            {
                // 即使该 tag 还没有任何缓存项，也要推进纪元：
                // 否则“读库 → 失效 → 写回旧值”的窗口无法被发现
                AdvanceEpoch();

                // 使用 TryRemove 方法安全地尝试移除
                if (tagTokenSources.TryRemove(tag, out CancellationTokenSource cts))
                {
                    // 注意：Cancel() 后的 CancellationTokenSource 一般不再重用，
                    // 所以这里选择移除。如果需要再次使用该标签，Set 方法中的 GetOrAdd 会创建新的。
                    cts.Cancel();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            lock (consistencyLock)
            {
                AdvanceEpoch();

                if (memoryCache is Microsoft.Extensions.Caching.Memory.MemoryCache mc)
                {
                    mc.Compact(1.0);
                }
            }
        }

        /// <summary>
        /// 在你的主要逻辑中定期调用这个方法
        /// </summary>
        public void CheckAndCompact()
        {
            bool shouldCompact = false;
            lock (syncLock)
            {
                shouldCompact = needsCompaction;
                needsCompaction = false; // 重置标志
            }

            if (shouldCompact)
            {
                if (memoryCache is Microsoft.Extensions.Caching.Memory.MemoryCache mc)
                {
                    // 清理50%
                    mc.Compact(0.5);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int Size()
        {
            if (memoryCache is Microsoft.Extensions.Caching.Memory.MemoryCache mc)
            {
                return mc.Count;
            }
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<CacheItemInfo> GetLatest100()
        {
            return latests.Reverse();
        }
    }
}
