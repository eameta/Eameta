using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Deployment;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Logging;
using Ea.Operational;
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold.Entitic;
using Ea.Web.Operational;
using Ea.Web.UI;
using Ea.Xml;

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

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(expressionContext, false);
            criteria.DistinctIfRadiant(true);

            ProcessFilterCondition(current, criteria);

            QueryConditions queryConditions = null;

            // 查询条件
            if (EnableQuery)
            {
                queryConditions = new QueryConditions(bentity.EntityName);
                current.Set(queryConditions);

                // 排序条件
                QueryOrders queryOrders = new QueryOrders() { EntityName = bentity.EntityName };
                if (InitialOrders != null)
                {
                    queryOrders.Append(InitialOrders);
                }
                else if (bentity.Entity.HasDefaultOrders())
                {
                    queryOrders.Append(bentity.Entity.DefaultOrders);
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

            if (bentity.Entity.Tree != null)
            {
                criteria.AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));
            }
            else
            {
                // 排序条件
                if (EnableQuery)
                {
                    QueryOrders queryOrders = current.Get<QueryOrders>();
                    if (!queryOrders.IsEmpty)
                    {
                        criteria.ClearOrder();
                        criteria.AddOrder(queryOrders.ToOrders());
                    }
                }
            }

            PagingInfo pagingInfo = null;
            if (EnablePaging)
            {
                pagingInfo = current.Get<WritablePagingInfo>().Value;
            }
            List<Edata> dataList = Inquiry.List(criteria, ref pagingInfo);
            current.SetMulti(dataList);
            if (EnablePaging)
            {
                current.Set(pagingInfo.ToWritable());
                current.Set<int>(RecordCount, pagingInfo.ItemCount);
            }
            else
            {
                // 不支持分页时
                current.Set<int>(RecordCount, dataList.Count);
            }

            current.Set(Operation.GetRuntimeReadAccess(RunningContext));

            if (ReusingCriteria)
            {
                current.Set(criteria.Disable());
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
            object[] specs = Operation.ToSpecs();

            if (EnableQuery)
            {
                current.Add<QueryConditions>(string.Empty, new PlainMultilingualText("查询条件"), specs)
                    .Add<QueryOrders>(String.Empty, new PlainMultilingualText("排序条件"), specs);
            }
            if (EnablePaging)
            {
                current.Add<WritablePagingInfo>();
            }

            current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs);

            current.Add<BentityRuntimeAccess>()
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
    }
}