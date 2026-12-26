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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Deployment;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Logging;
using Ea.Operational;
using Ea.Web.Data.Maintain;
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold.Entitic;
using Ea.Web.Operational;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 业务表操作多数据面板
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.View))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("c0d57403-5de6-4a31-a0b3-41037b30ba8b")] //0374d5c0e65d314aa0b341037b30ba8b
    public class BentityOperationMultiEdataPanel : Control, IBentityOperationControl, INamingContainer
    {
        private BentityOperation operation;

        /// <summary>
        /// 
        /// </summary>
        public BentityOperationMultiEdataPanel()
            : base(DataResourceCreatingType.InheritClearMulti)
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
        /// 启用查询
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool EnableQuery
        {
            get;
            set;
        }

        /// <summary>
        /// 是否包含标记删除数据
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression))]
        public virtual Expression IncludeDeleteFlag
        {
            get;
            set;
        }

        /// <summary>
        /// 初始排序条件
        /// </summary>
        [PropertyDesigner(Data1 = typeof(QueryExpressionResourceCreator))]
        public virtual OrderCollection InitialOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 启用分页
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool EnablePaging
        {
            get;
            set;
        }

        /// <summary>
        /// 每页记录数
        /// </summary>
        public virtual Expression PagingSize
        {
            get;
            set;
        }

        /// <summary>
        /// 是否查询记录总数
        /// </summary>
        public virtual bool? IsInquiringItemCount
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
        /// 重用查询
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool ReusingCriteria
        {
            get;
            set;
        }

        /// <summary>
        /// 支持批量选择
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool BatchChoiceEnable
        {
            get;
            set;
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
        /// 禁用树型表的排序
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool DisableTreeOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 记录数（用于显示名）
        /// </summary>
        private string RecordCount
        {
            get => nameof(RecordCount);
        }

        /// <summary>
        /// 收集上层数据上下文
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool CollectParent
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

        #region 数据上下文

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Bentity bentity = Operation.Bentity;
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

            ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, CreateQueryExpressionResource(RunningContext));
            expressionContext.Providers.Add(current.CreateExpressionContextProvider());

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(expressionContext, IncludeLob);
            criteria.DistinctIfRadiant(true);

            ProcessFilterCondition(current, criteria);

            QueryConditions queryConditions = null;

            // 查询条件
            if (queriable)
            {
                queryConditions = new QueryConditions(bentity.EntityName);
                current.Set(queryConditions);
            }

            // 排序条件
            if (enableUiOrders)
            {
                QueryOrders queryOrders = new QueryOrders() { EntityName = bentity.EntityName };
                if (InitialOrders != null)
                {
                    queryOrders.Append(InitialOrders);
                }
                current.Set(queryOrders);
            }

            // 分页信息
            if (EnablePaging)
            {
                int pagingSize = ApplicationCustom.Get(RunningContext).PagingSize;
                if (!Expression.IsNullOrEmpty(PagingSize))
                {
                    pagingSize = PagingSize.Evaluate<int>(RunningContext, CreateExpressionContext());
                }
                current.Set(new PagingInfo(pagingSize, GetIsInquiringItemCount()).ToWritable());
            }

            EnsureChildControls();
            ProdromalCollect(CollectParent ? parent : current);

            if (queryConditions != null)
            {
                criteria.Add(queryConditions.BuildCondition(), true);
            }

            bool includeDeleteFlag = false;
            if (!Expression.IsNullOrEmpty(IncludeDeleteFlag))
            {
                includeDeleteFlag = IncludeDeleteFlag.Evaluate<bool>(RunningContext, CreateExpressionContext());
            }

            Operation.ProcessCriteria(RunningContext, Principal.Current, criteria, includeDeleteFlag);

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
                        OrderCollection defaultOrders = bentity.Entity.GetDefaultOrders();
                        if (defaultOrders != null)
                        {
                            queryOrders.Append(defaultOrders);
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
                // 不支持分页时
                current.Set<int>(RecordCount, dt.Count);
            }
            else
            {
                PagingInfo pagingInfo = null;
                if (EnablePaging)
                {
                    pagingInfo = current.Get<WritablePagingInfo>().Value;
                }
                EdataTable dt = new EdataTable(bentity.Entity);
                dt.AddRange(Inquiry.List(criteria, ref pagingInfo));
                current.Set(dt);
                current.SetMulti(dt);
                if (EnablePaging)
                {
                    current.Set(pagingInfo.ToWritable());
                }
                current.Set<int>(RecordCount, pagingInfo == null ? dt.Count : pagingInfo.ItemCount);
            }

            current.Set(Operation.GetRuntimeReadAccess(RunningContext));

            if (ReusingCriteria)
            {
                current.Set(criteria.Disable());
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

            Bentity bentity = Operation.Bentity;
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


            object[] specs = Operation.ToSpecs();

            if (queriable)
            {
                current.Add<QueryConditions>(string.Empty, new PlainMultilingualText("查询条件"), specs);
            }

            if (enableUiOrders)
            {
                current.Add<QueryOrders>(String.Empty, new PlainMultilingualText("排序条件"), specs);
            }

            if (asTreeView)
            {
                // 查询需要使用本数据源，但实际不能使用，因为并未实际赋值
                current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("占位勿用"));
                current.Items.Add<EdataTree>(String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("页面树形根数据"));
            }
            else
            {
                current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("页面批量数据"));
                if (EnablePaging)
                {
                    current.Add<WritablePagingInfo>(String.Empty, new PlainMultilingualText(GetString<WritablePagingInfo>()));
                }
            }

            current.Add<BentityRuntimeAccess>(String.Empty, new PlainMultilingualText("页面字段权限"))
                .Add<EdataTable>(string.Empty, new PlainMultilingualText("页面表列数据"), specs)
                .Add<int>(RecordCount, new HandlerMultilingualText(rc => rc.Resource.GetPropertyString<BentityOperationMultiEdataPanel>(nameof(RecordCount))));

            if (ReusingCriteria)
            {
                current.Add<ICriteria>();
            }

            if (BatchChoiceEnable)
            {
                current.Add<IEdataChoice>(
                    string.Empty,
                    new HandlerMultilingualText(rc => rc.Resource.GetString(typeof(IEdataChoice))),
                    DataItemUpward.Instance, Operation.ToSpecs());
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            operation = runningContext.Service<IOperationService>().Get<BentityOperation>(OperationId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ExpressionResource CreateQueryExpressionResource(IRunningContext runningContext)
        {
            return CreateQueryExpressionResourceByMulti<Edata>(RunningContext, String.Empty, String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            if (OperationId.IsEmpty)
            {
                return;
            }

            BentityOperation bentityOperation = runningContext.Service<IOperationService>().Get<BentityOperation>(OperationId);

            EnablePaging = true;
            IsInquiringItemCount = true;
            EnableQuery = (bentityOperation.Bentity.Entity.Tree == null);

            RebuildPresence(runningContext, bentityOperation.Bentity, this);
        }

        #region 查询表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class QueryExpressionResourceCreator : AbstractControlExpressionResourceCreator<BentityOperationMultiEdataPanel>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, BentityOperationMultiEdataPanel control)
            {
                return control.CreateQueryExpressionResource(runningContext);
            }
        }

        #endregion

        #region 帮助类 - 重建布局

        /// <summary>
        /// 重建布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="host"></param>
        public static void RebuildPresence(IRunningContext runningContext, Bentity bentity, BentityOperationMultiEdataPanel host)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bentity), bentity);
            ArgumentValidation.CheckNull(nameof(host), host);

            host.Controls.Clear();

            Kernel kernel = runningContext.Kernel;

            if (host.EnableQuery)
            {
                // 便捷查询条件
                ControlAnatomy.Create<NormalQueryPanel>(runningContext)
                    .SetDynamicPresence(kernel.GetTypeId<NormalQueryPanelDynamicPresence>())
                    .AppendTo(host.Controls);
            }

            // 表格
            ControlAnatomy.Create<Table>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<ListTableDynamicPresence>())
                .AppendTo<Table>(host.Controls);

            // 分页条
            if (host.EnablePaging)
            {
                ControlAnatomy.Create<Pagination>(runningContext)
                    .SetDynamicPresence(kernel.GetTypeId<PaginationFullDynamicPresence>())
                    .AppendTo<Pagination>(host.Controls);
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
                BentityOperationMultiEdataPanel list = (BentityOperationMultiEdataPanel)instance;
                // 作为树视图
                // 非树表 时忽略
                return !list.Operation.Bentity.Entity.IsTree();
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
                BentityOperationMultiEdataPanel list = (BentityOperationMultiEdataPanel)instance;
                // 禁用树排序
                // 普通表 或 启用树视图 时忽略（前者完全无关，后者无法禁用树排序）
                return !list.Operation.Bentity.Entity.IsTree() || list.AsTreeView;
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
                BentityOperationMultiEdataPanel list = (BentityOperationMultiEdataPanel)instance;
                // 强制树排序时忽略
                return list.Operation.Bentity.Entity.IsTree() && !list.DisableTreeOrders;
            }
        }

        #endregion
    }
}