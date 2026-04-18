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

using Ea.Data.Grouping;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public sealed class GroupByOperation: BentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="groupBy"></param>
        internal GroupByOperation(IRunningContext runningContext, GroupBy groupBy)
        {
            GroupBy = groupBy;
            Bentity = GroupBy.Bentity;
            EntityName = Bentity.EntityName;
            DisplayName.AddCandidate(GroupBy.DisplayName);
            if (groupBy.PurviewPoint != null)
            {
                PurviewPointId = groupBy.PurviewPointId;
            }
            Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        public override Comb Id { get => GroupBy.Id; }

        /// <summary>
        /// 自动生成，非原生元模型
        /// </summary>
        public override bool IsMetaModel => false;

        /// <summary>
        /// 对应分组报表
        /// </summary>
        [XmlIgnore]
        public GroupBy GroupBy
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public override MetaMultilingualText DisplayName => GroupBy.DisplayName;

        /// <summary>
        /// 
        /// </summary>
        public override MultilingualText FullDisplayName => MultilingualText.JoinSlash(Bentity.DisplayName, GroupBy.DisplayName);
    }
}
