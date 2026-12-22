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

namespace Ea.Data.Caching
{
    /// <summary>
    /// 
    /// </summary>
    sealed class Token2CacheVisitor : AbstractDataCacheVisitor<DataIntKey, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Set(ITransaction transaction, DataIntKey key, string value)
        {
            Set(transaction, key, value, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="readEpoch">读取时记录的清理纪元；为 null 表示不做校验</param>
        public void Set(ITransaction transaction, DataIntKey key, string value, long? readEpoch)
        {
            List<string> tags = new List<string>();
            tags.Add(DataCache.BuildTagByDataIntKey(key));
            tags.Add(DataCache.BuildTagByEntity(key.EntitySn, DataCacheEntityTagType.Special));
            SetImpl(transaction, key, value, tags, readEpoch, Owner.CacheExpiration);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override byte[] Serialize(string value)
        {
            return Encoding.UTF8.GetBytes(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected override string Deserialize(byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
