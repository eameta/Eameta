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
using System.Diagnostics;
using System.Collections;
using System.Runtime.InteropServices;

namespace Ea.Caching
{
    /// <summary>
    /// 缓存项信息
    /// </summary>
    public sealed class CacheItemInfo
    {
        internal const string SEPARATOR = ":";

        private readonly string key;
        private readonly int dataSize;
        private readonly int size;
        private readonly ICollection<string> tags;
        private DateTime addAt;

        /// <summary>
        /// 缓存数据项
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataLength"></param>
        /// <param name="tags"></param>
        /// <param name="latestHitTime"></param>
        public CacheItemInfo(string key, int dataLength, IEnumerable<string> tags, DateTime latestHitTime)
        {
            Debug.Assert(key != null);

            // 处理键，加上访问者标识
            this.key = key;

            // 处理标签，加上访问者标识
            this.tags = new List<string>();
            if (tags != null)
            {
                foreach (string localTag in tags)
                {
                    this.tags.Add(localTag);
                }
            }
            this.tags = ((List<string>)this.tags).AsReadOnly();

            this.addAt = latestHitTime;

            dataSize = dataLength;

            // 总的大小
            size = dataSize + key.Length * 2 + sizeof(int) * 3 + sizeof(ulong) + 12;
            if (tags != null)
            {
                foreach (string tag in tags)
                {
                    size += tag.Length * 2;
                }
            }
        }

        /// <summary>
        /// 标识
        /// </summary>
        public string Key
        {
            get { return key; }
        }

        /// <summary>
        /// 数据大小
        /// </summary>
        public int DataSize
        {
            get { return dataSize; }
        }

        /// <summary>
        /// 大小
        /// </summary>
        public int Size
        {
            get { return size; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<string> Tags
        {
            get { return tags; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string InspectTags
        {
            get => CUtil.Join(Tags, ", ");
        }

        /// <summary>
        /// 加入时间
        /// </summary>
        public DateTime AddAt
        {
            get { return addAt; }
        }
    }
}