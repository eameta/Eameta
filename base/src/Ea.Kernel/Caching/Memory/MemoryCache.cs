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

using System;
using System.Collections.Generic;
using Ea.Concurrent;

namespace Ea.Caching.Memory;

/// <summary>
/// 内存式缓存
/// </summary>
public sealed class MemoryCache : ITaggedCache
{
    private readonly MemoryCacheImpl impl;
    private readonly ConcurrentInt32Counter visitorCounter;

    /// <summary>
    /// 内存式缓存
    /// </summary>
    /// <param name="sizeLimit"></param>
    /// <param name="countLimit"></param>
    public MemoryCache(int sizeLimit, int countLimit)
    {
        impl = new MemoryCacheImpl();
        visitorCounter = new ConcurrentInt32Counter();
    }

    /// <summary>
    /// 获取新访问者标识
    /// </summary>
    /// <returns></returns>
    public int NewVisitorKey()
    {
        return visitorCounter.Increment();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public byte[] Get(string key)
    {
        ArgumentValidation.CheckNull(nameof(key), key);
        return impl.Get(key) as byte[];
    }

    /// <summary>
    /// 数量
    /// </summary>
    public int Count
    {
        get { return impl.Size(); }
    }

    /// <summary>
    /// 设置缓存
    /// </summary>
    /// <param name="key"></param>
    /// <param name="data"></param>
    /// <param name="tags"></param>
    /// <param name="expiration"></param>
    public void Set(string key, byte[] data, ICollection<string> tags, TimeSpan? expiration = null)
    {
        ArgumentValidation.CheckNull(nameof(key), key);
        ArgumentValidation.CheckNull(nameof(data), data);
        impl.Set(key, data, data.Length, tags, expiration);
    }

    /// <summary>
    /// 移除指定标识的缓存
    /// </summary>
    /// <param name="key"></param>
    public void Remove(string key)
    {
        ArgumentValidation.CheckNull(nameof(key), key);
        impl.Remove(key);
    }

    /// <summary>
    /// 移除指定标签的缓存
    /// </summary>
    /// <param name="tag"></param>
    public void RemoveByTag(string tag)
    {
        ArgumentValidation.CheckNull(nameof(tag), tag);
        impl.InvalidateTag(tag);
    }

    /// <summary>
    /// 清空缓存
    /// </summary>
    public void Clear()
    {
        impl.Clear();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IEnumerable<CacheItemInfo> GetLatestN()
    {
        return impl.GetLatest100();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public int Size()
    {
        return impl.Size();
    }
}