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

using System.Collections.Generic;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据批量新增命令
    /// </summary>
    internal sealed class MetaItemBatchAddCommand : AbstractMetaCommand
    {
        private readonly List<MetaItem> metaItems;
        private readonly bool ignoreReadonly;

        /// <summary>
        /// 元数据批量新增命令
        /// </summary>
        /// <param name="type"></param>
        /// <param name="enumerable"></param>
        /// <param name="ignoreReadonly"></param>
        public MetaItemBatchAddCommand(MetaStoreType type, IEnumerable<MetaItem> enumerable, bool ignoreReadonly)
            : base(type)
        {
            Debug.AssertIsNotNull(enumerable);

            metaItems = new List<MetaItem>();
            foreach (MetaItem metaItem in enumerable)
            {
                metaItems.Add(metaItem);
            }
            this.ignoreReadonly = ignoreReadonly;
        }

        /// <summary>
        /// 执行
        /// </summary>
        protected override void Execute()
        {
            GetMao().BatchAdd(metaItems, ignoreReadonly);
        }
    }
}