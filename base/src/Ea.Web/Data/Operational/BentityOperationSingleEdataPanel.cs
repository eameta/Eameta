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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using Ea.Authorization;
using Ea.Web.Operational;
using Ea.Xml;
using Ea.Authentication;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 业务表操作单数据面板
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.View))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("6d298303-8fd2-4630-975d-de0645efce4f")] //0383296dd28f3046975dde0645efce4f
    public class BentityOperationSingleEdataPanel : Control, IBentityOperationControl, INamingContainer
    {
        private BentityOperation operation;

        /// <summary>
        /// 
        /// </summary>
        public BentityOperationSingleEdataPanel()
            : base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private BentityOperation Operation
        {
            get { return operation ??= GetOperation<BentityOperation>(OperationId); }
        }

        /// <summary>
        /// 筛选条件
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(QueryExpressionResourceCreator))]
        public virtual Expression FilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 初始排序条件
        /// </summary>
        [PropertyDesigner(Data1 = typeof(QueryExpressionResourceCreator))]
        public virtual OrderCollection Orders
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <param name="criteria"></param>
        protected virtual void ProcessFilterCondition(DataContext dataContext, ICriteria criteria)
        {
            if (FilterCondition != null)
            {
                criteria.Add(FilterCondition);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <param name="criteria"></param>
        protected virtual void ProcessOrders(DataContext dataContext, ICriteria criteria)
        {
            Bentity bentity = Operation.Bentity;
            if (bentity.Entity.Tree != null)
            {
                criteria.AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Bentity bentity = Operation.Bentity;

            ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, CreateQueryExpressionResource(RunningContext));
            expressionContext.Providers.Add(current.CreateExpressionContextProvider());

            ICriteria criteria = RunningContext.Actuator<IDao>()
                .CreateCriteria(expressionContext, true);
            Operation.ProcessCriteria(RunningContext, Principal.Current, criteria, true);
            criteria.SetMaxResults(1);

            ProcessFilterCondition(current, criteria);
            ProcessOrders(current, criteria);

            List<Edata> list = Inquiry.List(criteria, null);
            if (list.Count > 0)
            {
                current.Set(list[0]);
            }
            else
            {
                current.SetDisabled();
            }

            current.Set(Operation.GetRuntimeReadAccess(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            object[] specs = Operation.ToSpecs();
            current.Items.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs);
            current.Add<BentityRuntimeAccess>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Visible = !DataContext.Disabled;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ExpressionResource CreateQueryExpressionResource(IRunningContext runningContext)
        {
            return CreateQueryExpressionResourceBySingle<Edata>(RunningContext, String.Empty, String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            operation = runningContext.Service<IOperationService>().Get<BentityOperation>(OperationId);
        }

        #region 查询表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class QueryExpressionResourceCreator : AbstractControlExpressionResourceCreator<BentityOperationSingleEdataPanel>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, BentityOperationSingleEdataPanel control)
            {
                return control.CreateQueryExpressionResource(runningContext);
            }
        }

        #endregion
    }
}