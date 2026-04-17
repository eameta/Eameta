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
using System.IO;
using System.Text;
using Ea.Security;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [CommandInfection(typeof(IMetaFileService))]
    public sealed class MetaFileDeleteCommand: AbstractCommand
    {
        private readonly Comb id;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public MetaFileDeleteCommand(Comb id)
        {
            this.id = id;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            MetaFile file;
            if (!Service<IMetaFileService>().TryGet(id, out file))
            {
                return;
            }

            MetaItem metaItem = file.CreateCurrentMetaItem(Kernel);

            // 删除内容
            ICollection<MetaItem> contentItems = MetaUtil.GetAll(RunningContext, metaItem.StoreType, metaItem.Path, MetaSearchDepth.Children, true, null, true);
            foreach(MetaItem contentItem in contentItems)
            {
                Execute(MetaUtil.CreateDeleteCommand(RunningContext, contentItem));
            }

            Execute(MetaUtil.CreateDeleteCommand(RunningContext, metaItem));
        }
    }
}
