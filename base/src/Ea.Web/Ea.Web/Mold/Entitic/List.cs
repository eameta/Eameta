using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder]
    [XmlSerializable]
    [QueryString(WebUtil.QUERY_PARAM_Q, typeof(Expression), false)]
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
        /// 初始排序条件
        /// </summary>
        [PropertyDesigner(Data1 = typeof(QueryExpressionResourceCreator))]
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
        /// 按树状图显示
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool AsTreeView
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
            bool isTree = bentity.Entity.Tree != null;
            bool treeView = isTree && AsTreeView;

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

            if (!treeView)
            {
                // 查询条件
                QueryConditions queryConditions = new QueryConditions(bentity.EntityName);
                queryConditions.FixedCondition = externalCondition;
                current.Set(queryConditions);

                // 分页信息
                current.Set(new PagingInfo(pagingSize, GetIsInquiringItemCount()).ToWritable());
            }

            if (!isTree)
            {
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

            ProdromalCollect(current);

            ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, CreateQueryExpressionResource(RunningContext));
            expressionContext.Providers.Add(current.CreateExpressionContextProvider());

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(expressionContext, false);
            criteria.DistinctIfRadiant(true);

            if (!treeView)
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

            if (isTree)
            {
                criteria.AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));
            }
            else
            {
                // 排序条件
                QueryOrders queryOrders = current.Get<QueryOrders>();

                if (!queryOrders.IsEmpty)
                {
                    criteria.ClearOrder();
                    criteria.AddOrder(queryOrders.ToOrders());
                }
            }

            if (treeView)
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);

            BentityOperation operation = GetOperation();

            object[] specs = operation.ToSpecs();
            current.Add<EdataTable>(string.Empty, new PlainMultilingualText("页面表列数据"), specs)
                .Add<BentityRuntimeAccess>(String.Empty, new PlainMultilingualText("页面字段权限"));

            // 暂不考虑在内存中进行层次计算
            if (operation.Bentity.Entity.Tree != null && AsTreeView)
            {
                // 查询需要使用本数据源，但实际不能使用，因为并未实际赋值
                current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("占位勿用"));
                current.Items.Add<EdataTree>(String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("页面树形根数据"));
            }
            else
            {
                current.MultiItems.Add<Edata>(String.Empty, String.Empty).AddSpecs(specs).AddDisplayName(new PlainMultilingualText("页面批量数据"));
                current.Add<QueryConditions>(String.Empty, new PlainMultilingualText("页面查询条件"), specs)
                    .Add<WritablePagingInfo>(String.Empty, new PlainMultilingualText(GetString<WritablePagingInfo>()));

                // 层次型数据不能排序（因为有固定排序）
                if (!operation.Bentity.Entity.IsTree())
                {
                    current.Add<QueryOrders>(String.Empty, new PlainMultilingualText("页面排序条件"), specs);
                }
            }

            if (operation.Bentity.Entity.HasIdField)
            {
                current.Add<BatchChoice>(String.Empty, new PlainMultilingualText(GetString<BatchChoice>()));
            }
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
    }
}