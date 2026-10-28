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
using Ea.Expressive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractEdataToAnyFillingItem: BentityFillingItem
    {
        /// <summary>
        /// 
        /// </summary>
        public const string SOURCE_ITEM_KEY = "ItemSource";

        private JoinSequence sourceJoinSequence;
        private Bentity sourceBentity;

        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        public string SourceSourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourceJoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public JoinSequence SourceJoinSequence
        {
            get { return sourceJoinSequence; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string SourceEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity SourceBentity
        {
            get { return sourceBentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string SourceGlobalName
        {
            get => SourceDataItemResource?.GlobalName;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource SourceDataItemResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 来源表的数据资源（适合于查询方式和关系方式）
        /// </summary>
        [XmlIgnore]
        public ExpressionResource SourceQueryExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression SourceCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public OrderCollection SourceOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 来源数据随机排序
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool SourceRandomOrder
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual Expression SourceUpperLimit
        {
            get;
            set;
        } = ValueExpression.Create(1);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetSourceDesigningDisplayName(IRunningContext runningContext)
        {
            if (String.IsNullOrEmpty(SourceSourcePrefix))
            {
                return SourceBentity.DisplayName.Get(runningContext);
            }

            StringBuilder builder = new StringBuilder();
            builder.Append(ExpressionResource.GetBySourcePrefix(SourceSourcePrefix).DisplayName.Get(runningContext) ?? SourceSourcePrefix);
            if (SourceJoinSequence == null || SourceJoinSequence.IsEmpty)
            {
                builder.Append(".")
                    .Append(SourceBentity.DisplayName.Get(runningContext));
            }
            else
            {
                builder.Append(string.Format("[{0}]{1}", JoinSequenceUtil.GetDisplayName(runningContext, SourceJoinSequence),
                                            SourceBentity.DisplayName.Get(runningContext)));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetSourceDesigningPrompt(IRunningContext runningContext)
        {
            if (String.IsNullOrEmpty(SourceSourcePrefix))
            {
                return SourceBentity.GetDesigningDisplayName(runningContext);
            }

            StringBuilder builder = new StringBuilder();
            builder.Append(ExpressionResource.GetBySourcePrefix(SourceSourcePrefix).DisplayName.Get(runningContext) ?? SourceSourcePrefix);
            if (SourceJoinSequence == null || SourceJoinSequence.IsEmpty)
            {
                builder.Append(".")
                    .Append(SourceBentity.GetDesigningDisplayName(runningContext));
            }
            else
            {
                builder.Append(string.Format("[{0}]{1}", JoinSequenceUtil.GetDisplayName(runningContext, SourceJoinSequence),
                                            SourceBentity.GetDesigningDisplayName(runningContext)));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        #region 获取来源数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        protected bool TryGetSingleSource(IRunningContext runningContext, ExpressionContext expressionContext, out Edata source)
        {
            ICollection<Edata> sources = GetSources(runningContext, expressionContext);
            if (sources.Count > 0)
            {
                source = CUtil.First(sources);
                return true;
            }

            source = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected ICollection<Edata> GetSources(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            int sourceUpperLimit = 0;
            if (!Expression.IsNullOrEmpty(SourceUpperLimit))
            {
                sourceUpperLimit = SourceUpperLimit.Evaluate<int>(runningContext, expressionContext);
            }

            return string.IsNullOrEmpty(SourceSourcePrefix)
                         ? GetDirectSources(runningContext, expressionContext, sourceUpperLimit)
                         : GetRelationalSources(runningContext, expressionContext);
        }

        /// <summary>
        /// 关系定位方式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetRelationalSources(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata sourceStart = expressionContext.VariableSources.Get<Edata>(runningContext, SourceSourcePrefix);

            ICollection<Edata> results;
            if (String.IsNullOrEmpty(SourceJoinPrefix))
            {
                results = new Edata[] { sourceStart };
            }
            else
            {
                JoinSequence joinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, sourceStart.EntityName, SourceJoinPrefix);
                results = new DataIslandInquiry(runningContext).GetJoinings(runningContext, sourceStart.DataKey, joinSequence);
            }

            // 筛选条件为空的情况
            if (SourceCondition == null)
            {
                return results;
            }

            // 采用筛选条件来筛选
            List<Edata> filtered = new List<Edata>();
            ExpressionContext resultExpressionContext = new ExpressionContext(expressionContext, SourceQueryExpressionResource);
            foreach(Edata data in results)
            {
                resultExpressionContext.VariableSources.Set(SourceGlobalName, data);
                if (SourceCondition.Evaluate<bool>(runningContext, resultExpressionContext))
                {
                    filtered.Add(data);
                }
            }
            return filtered;
        }

        /// <summary>
        /// 直接查询方式（不通过关联查询）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        private ICollection<Edata> GetDirectSources(IRunningContext runningContext, ExpressionContext expressionContext, int limit)
        {
            ExpressionContext queryExpressionContext = new ExpressionContext(expressionContext, SourceQueryExpressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(queryExpressionContext, true);
            if (limit > 0 && limit < int.MaxValue)
            {
                criteria.SetMaxResults(limit);
            }
            if (SourceOrders != null)
            {
                criteria.AddOrder(SourceOrders);
            }
            criteria.Add(SourceCondition, true);
            return criteria.List();
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!string.IsNullOrEmpty(SourceEntityName))
            {
                // 直接数据表查询方式
                sourceBentity = runningContext.Service<IBentityService>().Get(SourceEntityName);
            }
            else
            {
                // 已有数据源
                // 找到起始数据表，并根据关联关系找到目的表
                sourceBentity = Parent.ExpressionResource.GetBySourcePrefix(SourceSourcePrefix).GetSpec<Bentity>();
                if (String.IsNullOrEmpty(SourceJoinPrefix))
                {
                    sourceJoinSequence = new JoinSequence(sourceBentity.Entity);
                }
                else
                {
                    sourceJoinSequence = JoinSequence.Parse(runningContext, sourceBentity.EntityName, SourceJoinPrefix);
                    sourceBentity = runningContext.Service<IBentityService>().Get(sourceJoinSequence.EndEntity.Name);
                }
            }

            SourceDataItemResource = DataItemResource.Create<Edata>(false, Id, SOURCE_ITEM_KEY, String.Empty)
                .AddSpecs(sourceBentity.ToSpecs())
                .AddDisplayName(new PlainMultilingualText("来源"));
            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] {nameof(SourceDataItemResource)}, null));

            SourceQueryExpressionResource = new ExpressionResource(ExpressionResource);
            SourceQueryExpressionResource.Queriables.Set(SourceDataItemResource.GlobalName);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="results"></param>
        protected override void CollectSourceValuesImpl(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary results)
        {
            base.CollectSourceValuesImpl(runningContext, expressionContext, results);
            if (!String.IsNullOrEmpty(SourceSourcePrefix))
            {
                BentityFilling.CollectValues(runningContext, expressionContext, SourceSourcePrefix, results);
            }
        }

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 与来源表强依赖（装填项未初始化时无法判定）
            if (SourceBentity != null && (MetaUtil.IsSameKey(targetModel, SourceBentity) || MetaUtil.IsSameKey(targetModel, SourceBentity.Entity)))
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            // 来源筛选条件、来源数量上限、来源排序中的字段引用属可断开依赖
            var (level3, model3) = Max(
                GetExpressionDependant(runningContext, targetModel, SourceQueryExpressionResource, SourceCondition),
                GetExpressionDependant(runningContext, targetModel, SourceQueryExpressionResource, SourceUpperLimit));

            if (SourceOrders != null)
            {
                foreach (Order order in SourceOrders)
                {
                    if (level3 == MetaModelDependentLevel.Breakable)
                    {
                        // 已判定为可断开依赖，无需继续分析
                        break;
                    }

                    (level3, model3) = Max((level3, model3),
                        GetExpressionDependant(runningContext, targetModel, SourceQueryExpressionResource, order.Expression));
                }
            }

            return Max((level, model), (level3, model3));
        }

        #endregion
    }
}
