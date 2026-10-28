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
    /// 
    /// </summary>
    public sealed class NullTaggedCache: ITaggedCache
    {
        private readonly static NullTaggedCache instance = new NullTaggedCache();

        /// <summary>
        /// 
        /// </summary>
        private NullTaggedCache()
        {
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return 0; }
        }

        /// <summary>
        /// 回收次数
        /// </summary>
        public int RecycleCount
        {
            get { return 0; }
        }

        /// <summary>
        /// 获取新访问者标识
        /// </summary>
        /// <returns></returns>
        public int NewVisitorKey()
        {
            return 1;
        }

        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public byte[] Get( string key )
        {
            return null;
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
        }

        /// <summary>
        /// 移除指定标识的缓存
        /// </summary>
        /// <param name="key"></param>
        public void Remove( string key )
        {
        }

        /// <summary>
        /// 移除指定标签的缓存
        /// </summary>
        /// <param name="tag"></param>
        public void RemoveByTag( string tag )
        {
        }

        /// <summary>
        /// 获取N个最近的命中的缓存项
        /// </summary>
        /// <returns></returns>
        public IEnumerable<CacheItemInfo> GetLatestN()
        {
            return null;
        }

        /// <summary>
        /// 获取缓存总大小
        /// </summary>
        /// <returns></returns>
        public int Size()
        {
            return 0;
        }

        /// <summary>
        /// 回收缓存
        /// </summary>
        /// <param name="force"></param>
        public void Recycle( bool force )
        {
            return;
        }

        /// <summary>
        /// 清空缓存
        /// </summary>
        public void Clear()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public static NullTaggedCache Instance
        {
            get { return instance; }
        }
    }
}
