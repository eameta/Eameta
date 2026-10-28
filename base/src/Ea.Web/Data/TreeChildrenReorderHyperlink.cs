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
using Ea.Web.Data.Operational;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("93056d03-8549-481d-95a3-9b03629f6012")] //036d059349851d4895a39b03629f6012
    public sealed class TreeChildrenReorderHyperlink : AbstractEdataHyperlink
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
        [XmlIgnore]
        public override ResponderKey ResponderKey
        {
            get { return base.ResponderKey; }
            set { base.ResponderKey = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            Entity entity = GetEntity(EntityName);
            if (entity.Tree == null)
            {
                Visible = false;
                return;
            }
            Parameters.Add(TreeChildrenReorder.PARAM_ENTITY, entity.Sn);

            Edata data = null;
            Edata filterData = null;
            if (ContainsEdata(DataContext))
            {
                data = GetEdata(DataContext);
                if (data.EntityName == EntityName)
                {
                    if (data.GetInt32(entity.Tree.ChildCountFieldName) <= 1)
                    {
                        Visible = false;
                        return;
                    }
                    Parameters.Add(TreeChildrenReorder.PARAM_PARENT, data.Id);
                }
                else if (entity.Tree.FilterSicite != null && data.EntityName == entity.Tree.FilterSicite.TargetEntityName)
                {
                    // 筛选引用单表的目标数据（即用于一级调序）
                    filterData = data;
                }
            }

            // 查询条件
            Expression filterCondition = FilterCondition;
            if (entity.Tree.FilterSicite != null)
            {
                if (filterData != null)
                {
                    // 一级调序
                    filterCondition = Expression.And(filterCondition, entity.Tree.FilterSicite.BuildEq(null, null, filterData.Id));
                }
                else if (data != null && data.EntityName == EntityName)
                {
                    filterCondition = Expression.And(filterCondition, entity.Tree.FilterSicite.BuildEq(null, null, data.GetDataKey(entity.Tree.FilterSicite)));
                }
            }

            if (!Expression.IsNullOrEmpty(filterCondition))
            {
                Expression replaced = filterCondition;
                if (!Expression.IsPlain(RunningContext, CreateQueryExpressionResource(RunningContext), filterCondition))
                {
                    ExpressionContext expressionContext = new ExpressionContext(CreateExpressionContext(), CreateQueryExpressionResource(RunningContext));
                    replaced = filterCondition.ToPlain(RunningContext, expressionContext);
                }
                // 处理条件，非查询量的变量和局部参数提前估值
                AddParameter(WebUtil.QUERY_PARAM_Q, new ExpressionCompressed(replaced).ToString());
            }

            if (ResponderKey.IsEmpty)
            {
                ResponderKey = Responder.Get<TreeChildrenReorder>(RunningContext).Key;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ExpressionResource CreateQueryExpressionResource(IRunningContext runningContext)
        {
            ExpressionResource expressionResource = new ExpressionResource(ExpressionResource);
            Bentity bentity = runningContext.Service<IBentityService>().Get(EntityName);
            VariableExpressionResourceProvider verp = new VariableExpressionResourceProvider(DesignId, null, bentity, string.Empty);
            expressionResource.Providers.Add(verp);
            expressionResource.Queriables.Set(verp.VariableSourceGlobalName);
            return expressionResource;
        }

        #region 查询表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class QueryExpressionResourceCreator : AbstractControlExpressionResourceCreator<TreeChildrenReorderHyperlink>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, TreeChildrenReorderHyperlink control)
            {
                return control.CreateQueryExpressionResource(runningContext);
            }
        }

        #endregion
    }
}