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

namespace Ea.Caching
{
    /// <summary>
    /// 带清理纪元的标签式缓存。
    /// </summary>
    /// <remarks>
    /// 用于消除 cache-aside 的“读旧值 → 清缓存 → 写回旧值”竞态：
    /// 读取时记录 <see cref="Epoch"/>，写回时携带该值；
    /// 若读取之后发生过任何清理（按 key、按 tag、清空、容量回收），
    /// 或该 key 已被其他线程写入，则写回被丢弃。
    /// 未实现本接口的缓存（如 <see cref="NullTaggedCache"/>）保持原有语义。
    /// </remarks>
    public interface IEpochTaggedCache
    {
        /// <summary>
        /// 当前清理纪元。任何删除、按标签删除、清空、容量回收都会推进它。
        /// </summary>
        long Epoch
        {
            get;
        }

        /// <summary>
        /// 读取缓存，并返回读取时记录的清理纪元（未命中时同样返回）。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="epoch">读取时的清理纪元，用于写回校验</param>
        /// <returns></returns>
        bool TryGet(string key, out byte[] data, out long epoch);

        /// <summary>
        /// 写回缓存，并校验读取之后是否发生过清理。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="tags"></param>
        /// <param name="readEpoch">读取时记录的清理纪元；为 null 表示不做校验（兼容旧调用）</param>
        /// <param name="expiration"></param>
        /// <returns>是否真正写入</returns>
        bool Set(string key, byte[] data, ICollection<string> tags, long? readEpoch, TimeSpan? expiration = null);
    }
}
