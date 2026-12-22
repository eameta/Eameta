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

using System.Diagnostics;
using Ea.Globalization;

namespace Ea.Meta
{
    /// <summary>
    /// 变更事务内设置元数据项（修改或新增），修改结果保存为暂存内容
    /// </summary>
    internal sealed class MetaItemSetTransactionCommand : AbstractMetaCommand
    {
        private readonly MetaItem metaItem;
        private readonly Comb transactionId;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="transactionId"></param>
        internal MetaItemSetTransactionCommand(MetaItem metaItem, Comb transactionId) : base(metaItem.StoreType)
        {
#if DEBUG
            Debug.AssertIsNotNull(metaItem);
#endif
            this.metaItem = metaItem;
            this.transactionId = transactionId;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            GetMao().SetInTransaction(metaItem, transactionId);
            if (metaItem.Lcid != 0)
            {
                MetaResourceManager.GetManager(Kernel).Clear(metaItem.Lcid);
            }
        }
    }

    /// <summary>
    /// 变更事务内删除元数据项，删除结果保存为暂存内容
    /// </summary>
    internal sealed class MetaItemDeleteTransactionCommand : AbstractMetaCommand
    {
        private readonly string localPath;
        private readonly int lcid;
        private readonly Comb transactionId;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="localPath"></param>
        /// <param name="lcid"></param>
        /// <param name="transactionId"></param>
        internal MetaItemDeleteTransactionCommand(MetaStoreType storeType, string localPath, int lcid, Comb transactionId) : base(storeType)
        {
            this.localPath = localPath;
            this.lcid = lcid;
            this.transactionId = transactionId;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            GetMao().RemoveInTransaction(localPath, lcid, transactionId);
            if (lcid != 0)
            {
                MetaResourceManager.GetManager(Kernel).Clear(lcid);
            }
        }
    }
}
