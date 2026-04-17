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
using System.Text;

namespace Ea.Caching
{
    /// <summary>
    /// 标签式缓存接口，支持通过标签来批量失效缓存
    /// </summary>
    public interface ITaggedCache
    {
        /// <summary>
        /// 数量
        /// </summary>
        int Count
        {
            get;
        }

        /// <summary>
        /// 获取新访问者标识
        /// </summary>
        /// <returns></returns>
        int NewVisitorKey();

        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        byte[] Get( string key );

        /// <summary>
        /// 设置缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <param name="tags"></param>
        void Set(string key, byte[] data, ICollection<string> tags);

        /// <summary>
        /// 移除指定标识的缓存
        /// </summary>
        /// <param name="key"></param>
        void Remove( string key );

        /// <summary>
        /// 移除指定标签的缓存
        /// </summary>
        /// <param name="tag"></param>
        void RemoveByTag( string tag );

        /// <summary>
        /// 获取N个最近缓存项
        /// </summary>
        /// <returns></returns>
        IEnumerable<CacheItemInfo> GetLatestN();

        /// <summary>
        /// 获取缓存总大小
        /// </summary>
        /// <returns></returns>
        int Size();

        /// <summary>
        /// 清空缓存
        /// </summary>
        void Clear();
    }
}
