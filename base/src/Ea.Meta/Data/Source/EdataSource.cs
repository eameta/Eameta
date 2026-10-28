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

using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Ea.Data.Source
{
    /// <summary>
    /// 
    /// </summary>
    [UsualMetaModel]
    [XmlSerializable]
    [GuidAttribute("9ad77403-ff7d-48cc-8d07-4d08836344c9")] //0374d79a7dffcc488d074d08836344c9
    public sealed class EdataSource: DataSource
    {
        private Expression offset;
        private Expression upperLimit;

        private JoinSequence joinSequence;

        /// <summary>
        /// 数据源前缀
        /// </summary>
        public string SourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 关系前缀
        /// </summary>
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence JoinSequence
        {
            get { return joinSequence; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 筛选条件
        /// </summary>
        public Expression FilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 视图主表筛选条件
        /// </summary>
        public Expression PrimaryCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 采用随机顺序
        /// </summary>
        [Obsolete]
        [XmlIgnoreValue(false)]
        public bool IsRandomOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 排序类型
        /// </summary>
        [XmlIgnoreValue(OrderType.Standard)]
        public OrderType OrderType
        {
            get;
            set;
        }

        /// <summary>
        /// 标准排序条件
        /// </summary>
        public OrderCollection Orders
        {
            get;
            set;
        }

        /// <summary>
        /// 按数组排序-数组值
        /// </summary>
        public Expression OrderArrayValue
        {
            get;
            set;
        }

        /// <summary>
        /// 按数组排序-目标字段
        /// </summary>
        [XmlIgnoreValue("")]
        public string OrderArrayFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据偏移（仅多数据源时有效）
        /// </summary>
        public Expression Offset
        {
            get { return IsMultiple ? offset : null; }
            set { offset = value; }
        }

        /// <summary>
        /// 数据上限（仅多数据源时有效）
        /// </summary>
        public Expression UpperLimit
        {
            get { return IsMultiple ? upperLimit : null; }
            set { upperLimit = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder().Append(Bentity.GetDesigningDisplayName(runningContext));

            /*
            if (GroupSize > 0)
            {
                builder.AppendFormat(", GroupSize={0}", GroupSize);
            }

            if (AsTable)
            {
                builder.Append(", AsTable");
            }*/

            ExpressionResource expressionResource = new ExpressionResource(Parent.ExpressionResource);
            expressionResource.Providers.Add(CreateTargetQueryExpressionResourceProvider(runningContext, Bentity));

            if (!Expression.IsNullOrEmpty(FilterCondition))
            {
                builder.AppendFormat(", 条件：{0}", FilterCondition.GetDisplayPlain(runningContext, expressionResource));
            }

            if (!Expression.IsNullOrEmpty(PrimaryCondition))
            {
                ExpressionResource primaryExpressionResource = Parent.ExpressionResource;
                primaryExpressionResource.Providers.Add(CreateTargetQueryExpressionResourceProvider(runningContext, runningContext.Service<IBentityService>().Get(Bentity.Entity.ViewPrimaryEntityName)));
                builder.AppendFormat(", 主表条件：{0}", ExpressionDisplayTextPlain.Get(runningContext, primaryExpressionResource, PrimaryCondition, ExpressionDisplayOptions.Default));
            }

            switch (OrderType)
            {
                case OrderType.Standard:
                    if (Orders != null && Orders.Count > 0)
                    {
                        builder.Append(", ").Append(runningContext.GetString(OrderType.Standard))
                            .AppendFormat("：{0}", ExpressionDisplayTextPlain.Get(runningContext, expressionResource, Orders, ExpressionDisplayOptions.Default));
                    }
                    break;

                case OrderType.Random:
                    builder.Append(", ").Append(runningContext.GetString(OrderType.Random));
                    break;

                case OrderType.ByArray:
                    builder.Append(", ").Append(runningContext.GetString(OrderType.ByArray))
                        .AppendFormat("：{0}, {1}", OrderArrayFieldName, ExpressionDisplayTextPlain.Get(runningContext, Parent.ExpressionResource, OrderArrayValue, ExpressionDisplayOptions.Default));
                    break;
            }

            if (!Expression.IsNullOrEmpty(UpperLimit))
            {
                builder.AppendFormat(", 限{0}条", UpperLimit.GetDisplayPlain(runningContext, expressionResource));
            }

            /*
            if (NoLock)
            {
                builder.Append(", NOLOCK");
            }*/

            return builder.ToString();
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (String.IsNullOrEmpty(SourcePrefix))
            {
                // 直接数据表查询方式
                Bentity = runningContext.Service<IBentityService>().Get(EntityName);
            }
            else
            {
                // 已有数据源
                // 找到起始数据表，并根据关联关系找到目的表
                ExpressionResource parentExpressionResource = Parent.ExpressionResource;
                Bentity = parentExpressionResource.GetBySourcePrefix(SourcePrefix).GetSpec<Bentity>();
                if (!String.IsNullOrEmpty(JoinPrefix))
                {
                    joinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, Bentity.EntityName, JoinPrefix);
                    Bentity = runningContext.Service<IBentityService>().Get(joinSequence.EndEntity.Name);
                }
            }

            DataItemResource = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, Id.ToString(), string.Empty)
                .AddSpecs(Bentity.ToSpecs()).AddDisplayName(ModelComment);
            VariableDataItemResources.Add(DataItemResource);

            // 多数据源时，增加上一个、下一个
            if (IsMultiple)
            {
                // 上一条
                Previous = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Previous)}", nameof(Previous))
                    .AddSpecs(Bentity.ToSpecs())
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketPrevious0, new PlainMultilingualText(ModelComment)));
                VariableDataItemResources.Add(Previous);
                // 下一条
                Next = DataItemResource.Create<Edata>(false, Parent.DataResourceOwnerId, $"{Id}_{nameof(Next)}", nameof(Next))
                    .AddSpecs(Bentity.ToSpecs())
                    .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketNext0, new PlainMultilingualText(ModelComment)));
                VariableDataItemResources.Add(Next);
            }

            ExpressionResource.Queriables.Set(DataItemResource.GlobalName);
            ExpressionResource.ToReadOnly();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override object GetSingleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ICollection<Edata> allData = GetAllData(runningContext, expressionContext);
            return allData.Count <= 0 ? null : CUtil.First<Edata>(allData);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override ICollection GetMultipleData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return new List<Edata>(GetAllData(runningContext, expressionContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetAllData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return string.IsNullOrEmpty(SourcePrefix)
                         ? GetDirects(runningContext, expressionContext)
                         : GetJoinings(runningContext, expressionContext);
        }

        /// <summary>
        /// 关联定位方式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetJoinings(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata sourceStart = expressionContext.VariableSources.Get<Edata>(runningContext, SourcePrefix);

            ICollection<Edata> results;
            if (String.IsNullOrEmpty(JoinPrefix))
            {
                results = new List<Edata>();
                results.Add(sourceStart);
            }
            else
            {
                results = new DataIslandInquiry(runningContext).GetJoinings(runningContext, sourceStart.DataKey, joinSequence);
            }

            // 筛选条件为空的情况
            if (FilterCondition == null)
            {
                return results;
            }

            ExpressionResource filterExpressionResource = new ExpressionResource(expressionContext.Resource);
            filterExpressionResource.Providers.Add(CreateTargetQueryExpressionResourceProvider(runningContext, Bentity));

            // 采用筛选条件来筛选
            List<Edata> filtered = new List<Edata>();
            foreach (Edata data in results)
            {
                ExpressionContext filterExpressionContext = new ExpressionContext(expressionContext, filterExpressionResource);
                filterExpressionContext.VariableSources.Set(DataItemResource.GlobalName, data);
                if (FilterCondition.Evaluate<bool>(runningContext, filterExpressionContext))
                {
                    filtered.Add(data);
                }
            }

            switch (OrderType)
            {
                case OrderType.Standard:
                    if (Orders.Count > 0)
                    {
                        // 只支持字段排序，不支持表达式或带先决条件的排序
                        EdataSorte edataSorte = new EdataSorte(runningContext, Bentity.Entity, Orders);
                        filtered.Sort(edataSorte.Compare);
                    }
                    break;

                case OrderType.Random:
                    filtered = filtered.OrderBy(d => RandomNumberGenerator.GetInt32(int.MinValue, int.MaxValue)).ToList();
                    break;

                case OrderType.ByArray:
                    ProcessByArrayOrder(runningContext, expressionContext, filtered);
                    break;
            }

            return filtered;
        }

        /// <summary>
        /// 直接查询方式（不通过数据岛）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private List<Edata> GetDirects(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ExpressionResource expressionResource = new ExpressionResource(expressionContext.Resource);
            expressionResource.Providers.Add(CreateTargetQueryExpressionResourceProvider(runningContext, Bentity));
            expressionResource.Queriables.Set(DataItemResource.GlobalName);

            expressionContext = new ExpressionContext(expressionContext, expressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, true);
            switch (OrderType)
            {
                case OrderType.Standard:
                    if (Orders != null)
                    {
                        criteria.AddOrder(Orders);
                    }
                    break;

                case OrderType.Random:
                    criteria.IsRandomOrder = true;
                    break;

                case OrderType.ByArray:
                    // 按数组排序，不处理查询接口，在查询后处理结果
                    break;
            }
            criteria.Add(FilterCondition, true);

            if (!Expression.IsNullOrEmpty(Offset))
            {
                int offsetValue = Offset.Evaluate<int>(runningContext, expressionContext);
                if (offsetValue >= 0)
                {
                    criteria.SetFirstResult(offsetValue);
                }
            }

            if (!Expression.IsNullOrEmpty(UpperLimit))
            {
                int upperLimitValue = UpperLimit.Evaluate<int>(runningContext, expressionContext);
                if (upperLimitValue > 0)
                {
                    criteria.SetMaxResults(upperLimitValue);
                }
            }
            List<Edata> results = criteria.List();

            // 处理按数组排序
            if (OrderType == OrderType.ByArray)
            {
                ProcessByArrayOrder(runningContext, expressionContext, results);
            }

            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="results"></param>
        private void ProcessByArrayOrder(IRunningContext runningContext, ExpressionContext expressionContext, List<Edata> results)
        {
            Array orderArray = OrderArrayValue.Evaluate<Array>(runningContext, expressionContext);
            EntityField orderArrayField = Bentity.Entity.Fields[OrderArrayFieldName];
            Dictionary<object, int> orderMap = new();
            int index = 0;
            foreach (var orderItem in orderArray)
            {
                orderMap[orderItem] = index++;
            }
            results.Sort((d1, d2) =>
            {
                object key1 = d1[orderArrayField.Index];
                if (!orderMap.TryGetValue(key1, out int index1))
                {
                    index1 = int.MaxValue;
                }
                object key2 = d2[orderArrayField.Index];
                if (!orderMap.TryGetValue(key2, out int index2))
                {
                    index2 = int.MaxValue;
                }
                return Comparer<int>.Default.Compare(index1, index2);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetBentity"></param>
        /// <returns></returns>
        public VariableExpressionResourceProvider CreateTargetQueryExpressionResourceProvider(IRunningContext runningContext, Bentity targetBentity)
        {
            return new VariableExpressionResourceProvider(Parent.DataResourceOwnerId, Id.ToString(), targetBentity, string.Empty) { DisplayName = "本数据源表" };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="edataSource"></param>
        /// <param name="targetBentity"></param>
        /// <param name="expressionResource"></param>
        public static void PrepareQuery(IRunningContext runningContext, EdataSource edataSource, Bentity targetBentity, ExpressionResource expressionResource)
        {
            VariableExpressionResourceProvider verp = edataSource.CreateTargetQueryExpressionResourceProvider(runningContext, targetBentity);
            expressionResource.Providers.Add(verp);
            expressionResource.Queriables.Set(verp.VariableSourceGlobalName);
        }
    }
}
