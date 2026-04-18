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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Xml;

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

        private Bentity bentity;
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
            get { return bentity; }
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
        [XmlIgnoreValue(false)]
        public bool IsRandomOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 排序条件
        /// </summary>
        public OrderCollection Orders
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
                builder.AppendFormat(", 主表条件：{0}", primaryExpressionResource);
            }

            if (IsRandomOrder)
            {
                builder.Append(", 随机排序");
            }
            else if (Orders != null && Orders.Count > 0)
            {
                builder.AppendFormat(", 排序：{0}", ExpressionDisplayTextPlain.Get(runningContext, expressionResource, Orders, ExpressionDisplayOptions.Default));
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
                bentity = runningContext.Service<IBentityService>().Get(EntityName);
            }
            else
            {
                // 已有数据源
                // 找到起始数据表，并根据关联关系找到目的表
                ExpressionResource parentExpressionResource = Parent.ExpressionResource;
                bentity = parentExpressionResource.GetBySourcePrefix(SourcePrefix).GetSpec<Bentity>();
                if (!String.IsNullOrEmpty(JoinPrefix))
                {
                    joinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, bentity.EntityName, JoinPrefix);
                    bentity = runningContext.Service<IBentityService>().Get(joinSequence.EndEntity.Name);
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

            if (IsRandomOrder)
            {
                Random random = new Random();
                filtered = filtered.OrderBy(d => random.Next()).ToList();
            }
            else if (Orders.Count > 0)
            {
                // 只支持字段排序，不支持表达式或带先决条件的排序
                EdataSorte edataSorte = new EdataSorte(runningContext, Bentity.Entity, Orders);
                filtered.Sort(edataSorte.Compare);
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
            if (IsRandomOrder)
            {
                criteria.IsRandomOrder = true;
            }
            else
            {
                if (Orders != null)
                {
                    criteria.AddOrder(Orders);
                }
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
            return criteria.List();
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
