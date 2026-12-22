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
    internal sealed class EdataCacheVisitor : AbstractDataCacheVisitor<DataKey, Edata>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected override Edata Deserialize(byte[] bytes)
        {
            Edata data = (Edata)base.Deserialize(bytes);
            data.Initialize(Owner.RunningContext);
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="transaction"></param>
        /// <param name="data"></param>
        public void Set(AdoTransaction transaction, Edata data)
        {
            Set(transaction, data, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="data"></param>
        /// <param name="readEpoch">读取时记录的清理纪元；为 null 表示不做校验</param>
        public void Set(AdoTransaction transaction, Edata data, long? readEpoch)
        {
#if DEBUG
            Debug.AssertIsNotNull(data);
#endif
            List<string> tags = new List<string>();
            tags.Add(DataCache.BuildTagByDataKey(data.DataKey));
            tags.Add(DataCache.BuildTagByEntity(data.EntitySn, DataCacheEntityTagType.Special));

            SetImpl(transaction, data.DataKey, data, tags, readEpoch, Owner.CacheExpiration);
        }
    }
}