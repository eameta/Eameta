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

using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Data.Converge;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder]
    [XmlSerializable]
    [QueryString(WebUtil.QUERY_PARAM_Q, typeof(ExpressionCompressed), false)]
    [ResponderExtension(typeof (ListResponderExtension), Category = ResponderCategory.Bentity)]
    [Guid("71da6208-19d6-462d-ac32-d3f29cb3bfbe")] //0862da71d6192d46ac32d3f29cb3bfbe
    public sealed class List : AbstractDesignablePageControl<ListResponderExtension>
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
        /// 是否包含标记删除数据
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression))]
        public Expression IncludeDeleteFlag
        {
            get;
            set;
        }

        /// <summary>
        /// 初始排序条件（普通表有效，按普通数据显示且禁用树形排序的树表有效）
        /// </summary>
        [PropertyDesigner(Data1 = typeof(QueryExpressionResourceCreator), IgnoreDynamicPredict = typeof(IgnoreDynamicInitialOrders))]
        public OrderCollection InitialOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 每页记录数
        /// </summary>
        public Expression PagingSize
        {
            get;
            set;
        }

        /// <summary>
        /// 是否查询记录总数
        /// </summary>
        public bool? IsInquiringItemCount
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool GetIsInquiringItemCount()
        {
            return IsInquiringItemCount ?? ApplicationCustom.Get(RunningContext).IsInquiringItemCount;
        }

        /// <summary>
        /// 启用树视图
        /// </summary>
        [AdvancedProperty]
        [PropertyDesigner(InstantSaving = true, IgnoreDynamicPredict = typeof(IgnoreDynamicAsTreeView))]
        [XmlIgnoreValue(false)]
        public bool AsTreeView
        {
            get;
            set;
        }

        /// <summary>
        /// 禁用树排序
        /// </summary>
        [AdvancedProperty]
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicDisableTreeOrders))]
        [XmlIgnoreValue(false)]
        public bool DisableTreeOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 包含大字段
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IncludeLob
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private BentityOperation GetOperation()
        {
            return GetResponderExtension().BentityOperation;
        }

        #region 数据上下文

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            ListResponderExtension extension = GetResponderExtension();
            Bentity bentity = extension.Bentity;
            // 树表
            bool isTree = bentity.Entity.Tree != null;
            // 采用树视图
            bool asTreeView = isTree && AsTreeView;
            // 允许用户交互查询条件
            bool queriable = !asTreeView;
            // 允许用户交互界面排序 - 普通表 或 禁用树排序的树表
            bool enableUiOrders = !isTree || DisableTreeOrders;
            // 强制树排序 - 树形表 且 没有禁用树排序
            bool forceTreeOrders = isTree && !DisableTreeOrders;
            // enableUiOrders和forceTreeOrders实际上互斥，这么写只是易于理解

            Expression externalCondition = null;
            if (QueryString.TryGet(WebUtil.QUERY_PARAM_Q, out ExpressionCompressed externalConditionCompressed))
            {
                externalCondition = externalConditionCompressed.Value;
            }

            int pagingSize = ApplicationCustom.Get(RunningContext).PagingSize;
            if (!Expression.IsNullOrEmpty(PagingSize))
            {
                pagingSize = PagingSize.Evaluate<int>(RunningContext, CreateExpressionContext());
            }

            if (queriable)
            {
                // 查询条件
                QueryConditions queryConditions = new QueryConditions(bentity.EntityName);
                queryConditions.FixedCondition = externalCondition;
                current.Set(queryConditions);

                // 分页信息
                current.Set(new PagingInfo(pagingSize, GetIsInquiringItemCount()).ToWritable());
            }

            if (enableUiOrders)
            {
                // 排序条件
                QueryOrders queryOrders = new QueryOrders() { EntityName = bentity.EntityName };
                if (InitialOrders != null)
                {
                    queryOrders.Append(InitialOrders);
                }
                current.Set(queryOrders);
            }

            // 页面级聚合值：由聚合控件在预收集阶段登记表达式，主查询完成后统一求值
            ConvergeScalars convergeScalars = new ConvergeScalars();
            current.Set(convergeScalars);

            ProdromalCollect(current);

            ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, CreateQueryExpressionResource(RunningContext));
            expressionContext.Providers.Add(current.CreateExpressionContextProvider());
            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(expressionContext, IncludeLob);
            criteria.DistinctIfRadiant(true);

            if (queriable)
            {
                QueryConditions queryConditions = current.Get<QueryConditions>();
                criteria.Add(queryConditions.BuildCondition(), true);
            }

            if (FilterCondition != null)
            {
                criteria.Add(FilterCondition);
            }

            bool includeDeleteFlag = false;
            if (!Expression.IsNullOrEmpty(IncludeDeleteFlag))
            {
                includeDeleteFlag = IncludeDeleteFlag.Evaluate<bool>(RunningContext, CreateExpressionContext());
            }

            extension.BentityOperation.ProcessCriteria(RunningContext, Principal.Current, criteria, includeDeleteFlag);
            if (extension.BentityOperation is QueryOperation queryOperation)
            {
                queryOperation.ProcessQuery(RunningContext, criteria);
            }

            if (forceTreeOrders)
            {
                criteria.AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));
            }
            else
            {
                // 排序条件
                if (enableUiOrders)
                {
                    QueryOrders queryOrders = current.Get<QueryOrders>();
                    // 排序为空时，加入表默认排序
                    if (queryOrders.IsEmpty)
                    {
                        if (queryOrders.Default != null && queryOrders.Default.Count > 0)
                        {
                            // 动态收集到的默认排序
                            queryOrders.Append(queryOrders.Default);
                        }
                        else
                        {
                            // 表上定义的默认排序
                            OrderCollection defaultOrders = bentity.Entity.GetDefaultOrders();
                            if (defaultOrders != null)
                            {
                                queryOrders.Append(defaultOrders);
                            }
                        }
                    }

                    if (!queryOrders.IsEmpty)
                    {
                        criteria.ClearOrder();
                        criteria.AddOrder(queryOrders.ToOrders());
                    }
                }
                else
                {
                    if (InitialOrders != null && InitialOrders.Count > 0)
                    {
                        criteria.AddOrder(InitialOrders);
                    }
                }
            }

            if (asTreeView)
            {
                EdataTable dt = new EdataTable(bentity.Entity);
                dt.AddRange(Inquiry.List(criteria, null));
                current.Set(dt);
                EdataForest edataForest = new EdataForest(bentity.Entity, dt);
                current.Set<EdataTree>(edataForest.Tree ?? new EdataTree(new Edata(bentity.Entity)));
            }
            else
            {
                PagingInfo pagingInfo = current.Get<WritablePagingInfo>().Value;
                EdataTable dt = new EdataTable(bentity.Entity);
                dt.AddRange(Inquiry.List(criteria, ref pagingInfo));
                current.Set(dt);
                current.SetMulti(dt);
                current.Set(pagingInfo.ToWritable());
            }

            // 页面级聚合：主查询完成后用同一 criteria 统一求值（标量查询忽略选择列、排序与分页）
            if (!criteria.IsNothing)
            {
                convergeScalars.SetInquirer(expressions => criteria.ExecuteScalar(expressions));
                convergeScalars.Inquire();
            }

            current.Set(extension.BentityOperation.GetRuntimeReadAccess(RunningContext));

            // 批量选择
            if (bentity.Entity.HasIdField)
            {
                string inputName = nameof(BatchChoice) + "Input";
                BatchChoice batchChoice = new BatchChoice(
                    JoinUniqueId(UniqueId, nameof(BatchChoice)),
                    JoinClientId(ClientId, inputName),
                    JoinUniqueId(UniqueId, inputName),
                    true);
                current.Set(batchChoice);
            }
        }

        #endregion

        #region 数据资源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);

            BentityOperation operation = GetOperation();
            Bentity bentity = operation.Bentity;
            // 树表
            bool isTree = bentity.Entity.Tree != null;
            // 采用树视图
            bool asTreeView = isTree && AsTreeView;
            // 允许用户交互查询条件
            bool queriable = !asTreeView;
            // 允许用户交互界面排序 - 普通表 或 禁用树排序的树表
            bool enableUiOrders = !isTree || DisableTreeOrders;
            // 强制树排序 - 树形表 且 没有禁用树排序
            bool forceTreeOrders = isTree && !DisableTreeOrders;
            // enableUiOrders和forceTreeOrders实际上互斥，这么写只是易于理解

            object[] specs = operation.ToSpecs();
            current.Add<EdataTable>(string.Empty, new PlainMultilingualText("页面表列数据"), specs)
                .Add<BentityRuntimeAccess>(String.Empty, new PlainMultilingualText("页面字段权限"));

            if (queriable)
            {
                current.Add<QueryConditions>(String.Empty, new PlainMultilingualText("页面查询条件"), specs);
            }

            if (enableUiOrders)
            {
                current.Add<QueryOrders>(String.Empty, new PlainMultilingualText("页面排序条件"), specs);
            }

            // 暂不考虑在内存中进行层次计算
            if (asTreeView)
            {
                // 查询需要使用本数据源，但实际不能使用，因为并未实际赋值
                current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("占位勿用"));
                current.Items.Add<EdataTree>(String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("页面树形根数据"));
            }
            else
            {
                current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("页面批量数据"));
                current.Add<WritablePagingInfo>(String.Empty, new PlainMultilingualText(GetString<WritablePagingInfo>()));
            }

            if (operation.Bentity.Entity.HasIdField)
            {
                current.Add<BatchChoice>(String.Empty, new PlainMultilingualText(GetString<BatchChoice>()));
            }

            // 页面级聚合值（由聚合控件登记、主查询后统一求值）
            current.Add<ConvergeScalars>(String.Empty, new PlainMultilingualText("页面聚合值"));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ExpressionResource CreateQueryExpressionResource(IRunningContext runningContext)
        {
            return CreateQueryExpressionResourceByMulti<Edata>(runningContext, String.Empty, String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);
            RenderBatchChoiceInput(writer);
        }

        #region 查询表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class QueryExpressionResourceCreator : AbstractControlExpressionResourceCreator<List>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, List control)
            {
                return control.CreateQueryExpressionResource(runningContext);
            }
        }

        #endregion

        #region 属性动态忽略判断器

        /// <summary>
        /// 树视图
        /// </summary>
        private sealed class IgnoreDynamicAsTreeView : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 作为树视图
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                List list = (List)instance;
                // 作为树视图
                // 非树表 时忽略
                return !list.GetOperation().Bentity.Entity.IsTree();
            }
        }

        /// <summary>
        /// 禁用树排序
        /// </summary>
        private sealed class IgnoreDynamicDisableTreeOrders : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                List list = (List)instance;
                // 禁用树排序
                // 普通表 或 启用树视图 时忽略（前者完全无关，后者无法禁用树排序）
                return !list.GetOperation().Bentity.Entity.IsTree() || list.AsTreeView;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicInitialOrders : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                List list = (List)instance;
                // 强制树排序时忽略
                return list.GetOperation().Bentity.Entity.IsTree() && !list.DisableTreeOrders;
            }
        }

        #endregion
    }
}