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
using System.Runtime.InteropServices;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Expressive;
using Ea.Data;
using Ea.Data.Grouping;
using Ea.Data.Operational;
using Ea.Data.Expressive;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 分组报表查看页
    /// </summary>
    [Presence]
    [XmlSerializable]
    [MultipleResponder]
    [ResponderExtension(typeof(GroupByResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("f49b7f03-84b2-48e6-8c6f-5704da7ae839")] //037f9bf4b284e6488c6f5704da7ae839
    public sealed class GroupByPage : AbstractDesignablePageControl<GroupByResponderExtension>
    {
        /// <summary>
        /// 筛选条件
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(QueryExpressionResourceCreator))]
        public Expression FilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            GroupByOperation operation = GetResponderExtension().GroupByOperation;
            GroupBy groupBy = operation.GroupBy;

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
            inquirer.Condition = Expression.And(FilterCondition, current.Get<QueryConditions>().BuildCondition());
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
            GroupBy groupBy = GetResponderExtension().GroupByOperation.GroupBy;
            object[] specs = groupBy.ToSpecs();
            current.Add<GroupByResult>(specs)
                .Add<QueryConditions>(specs)
                .Add<QueryOrders>(specs)
                .Add<WritablePagingInfo>();
            current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs);
            if (groupBy.EnableTotal)
            {
                current.Add<Edata>(specs);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="groupBy"></param>
        /// <returns></returns>
        public static Responder NullSafeGetResponder(IRunningContext runningContext, GroupBy groupBy)
        {
            Responder responder;
            if (TryGetResponder(runningContext, groupBy, out responder))
            {
                return responder;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="groupBy"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, GroupBy groupBy, out Responder responder)
        {
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(GroupByPage));
            foreach(Responder r in mold.GetResponders(runningContext))
            {
                GroupByResponderExtension re = (GroupByResponderExtension)r.GetExtension(runningContext);
                if (re.GroupByOperation.GroupBy.Id == groupBy.Id)
                {
                    responder = r;
                    return true;
                }
            }
            responder = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ExpressionResource CreateQueryExpressionResource(IRunningContext runningContext)
        {
            return CreateQueryExpressionResourceByMulti<Edata>(runningContext, String.Empty, String.Empty);
        }

        #region 查询表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class QueryExpressionResourceCreator : AbstractControlExpressionResourceCreator<GroupByPage>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, GroupByPage control)
            {
                return control.CreateQueryExpressionResource(runningContext);
            }
        }

        #endregion
    }
}
