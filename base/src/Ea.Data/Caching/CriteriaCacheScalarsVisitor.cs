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
using Ea.Data.Engine;

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class CriteriaCacheScalarsVisitor : AbstractDataCacheVisitor<string, object[]>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected override object[] Deserialize(byte[] bytes)
        {
            return BaseTypeUtil.GetObjects(bytes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="cacheKey"></param>
        /// <param name="value"></param>
        /// <param name="entitySns"></param>
        public void Set(AdoTransaction transaction, string cacheKey, object[] value, ICollection<int> entitySns)
        {
            Set(transaction, cacheKey, value, entitySns, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="cacheKey"></param>
        /// <param name="value"></param>
        /// <param name="entitySns"></param>
        /// <param name="readEpoch">读取时记录的清理纪元；为 null 表示不做校验</param>
        public void Set(AdoTransaction transaction, string cacheKey, object[] value, ICollection<int> entitySns, long? readEpoch)
        {
#if DEBUG
            Debug.AssertIsNotNull(value);
            Debug.AssertIsNotNull(entitySns);
#endif

            List<string> tags = new List<string>();
            foreach(int entitySn in entitySns)
            {
                tags.Add(DataCache.BuildTagByEntity(entitySn, DataCacheEntityTagType.Every));
            }
            SetImpl(transaction, cacheKey, value, tags, readEpoch, Owner.CacheExpiration);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override byte[] Serialize(object[] value)
        {
            return BaseTypeUtil.GetBytes(value);
        }
    }
}