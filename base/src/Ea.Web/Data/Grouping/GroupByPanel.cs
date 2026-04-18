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

using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Grouping;
using Ea.Data.Operational;
using Ea.Web.Mold.Entitic;
using Ea.Web.Operational;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Data.Grouping
{
    /// <summary>
    /// 分组报表面板
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("07d68003-ddbf-4b30-ad47-44e3445e49bf")] //0380d607bfdd304bad4744e3445e49bf
    public sealed class GroupByPanel : Control, IBentityOperationControl, INamingContainer
    {
        private GroupByOperation operation;

        /// <summary>
        /// 
        /// </summary>
        public GroupByPanel()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private GroupByOperation Operation
        {
            get { return operation ??= GetOperation<GroupByOperation>(OperationId); }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            GroupBy groupBy = Operation.GroupBy;

            // 查询条件
            QueryConditions queryConditions = new QueryConditions(groupBy.Bentity.EntityName);
            current.Set(queryConditions);
            // 排序条件
            QueryOrders queryOrders = new QueryOrders() { EntityName = groupBy.Bentity.EntityName };
            current.Set(queryOrders);
            // 分页信息
            current.Set(new PagingInfo(20).ToWritable());

            ProdromalCollect(current);
            groupBy.PrepareOrders(RunningContext, queryOrders);

            GroupByInquirer inquirer = new GroupByInquirer(RunningContext, groupBy);
            inquirer.Condition = current.Get<QueryConditions>().BuildCondition();
            inquirer.Orders = queryOrders.ToOrders();
            inquirer.PagingInfo = current.Get<WritablePagingInfo>().Value;
            inquirer.Inquire(RunningContext);
            current.Set(inquirer.Result);
            current.SetMulti<Edata>(inquirer.Result.Main);
            current.Set(inquirer.PagingInfo.ToWritable());
            if (groupBy.EnableTotal)
            {
                current.Set(inquirer.Result.Total);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            GroupBy groupBy = Operation.GroupBy;
            object[] specs = groupBy.ToSpecs();
            current.Add<GroupByResult>(specs)
                .AddMulti<Edata>(specs)
                .Add<QueryConditions>(specs)
                .Add<QueryOrders>(specs)
                .Add<WritablePagingInfo>();
            if (groupBy.EnableTotal)
            {
                current.Add<Edata>(specs);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            Append(new Table().SetDynamicPresence(runningContext.Kernel.GetTypeId<GroupByTableDynamicPresence>()));
        }
    }
}
