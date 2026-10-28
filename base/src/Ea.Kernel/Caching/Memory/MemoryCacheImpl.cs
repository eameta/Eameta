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
        private bool needsCompaction = false;

        /// <summary>
        /// 
        /// </summary>
        public MemoryCacheImpl(): this(20, 100)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sizeLimit"></param>
        /// <param name="latestCount"></param>
        public MemoryCacheImpl(int sizeLimit, int latestCount)
        {
            this.latestCount = latestCount;
            var services = new ServiceCollection();
            services.AddMemoryCache(options =>
            {
                options.SizeLimit = sizeLimit * 1024 * 1024;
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
        /// 
        /// </summary>
        /// <param name="key"></param>
        public void Remove(string key)
        {
            memoryCache.Remove(key);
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
            // 使用 TryRemove 方法安全地尝试移除
            if (tagTokenSources.TryRemove(tag, out CancellationTokenSource cts))
            {
                // 注意：Cancel() 后的 CancellationTokenSource 一般不再重用，
                // 所以这里选择移除。如果需要再次使用该标签，Set 方法中的 GetOrAdd 会创建新的。
                cts.Cancel();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            if (memoryCache is Microsoft.Extensions.Caching.Memory.MemoryCache mc)
            {
                mc.Compact(1.0);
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
