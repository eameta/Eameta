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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractExistedEdataAction: AbstractEdataAction
    {
        /// <summary>
        /// 直接指定目标表
        /// </summary>
        public const string RES_DIRECTLY_TARGET = "DirectlyTarget";

        private Bentity targetBentity;
        private JoinSequence joinSequence;

        /// <summary>
        /// 数据源前缀
        /// </summary>
        [XmlIgnoreValue("")]
        public string SourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 关系前缀
        /// </summary>
        [XmlIgnoreValue("")]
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
        [XmlIgnoreValue("")]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return targetBentity; }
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
        /// 排序条件
        /// </summary>
        public OrderCollection Orders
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
        /// 数据上限
        /// </summary>
        public Expression UpperLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource TargetIndex
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource TargetTotalCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 查询方式时，用于查询的表达式上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public ExpressionResource CreateTargetQueryExpressionResource(IRunningContext runningContext, string targetEntityName)
        {
            Bentity targetBentity = string.IsNullOrEmpty(targetEntityName) ? null : runningContext.Service<IBentityService>().Get(targetEntityName);
            // 新增时ExpressionResourceWithDataSources为空，因为此时尚未初始化
            ExpressionResource expressionResource = new ExpressionResource(ExpressionResourceWithDataSources?? Parent.ExpressionResourceWithDataSources);
            if (targetBentity != null)
            {
                expressionResource.Providers.Add(CreateTargetQueryExpressionResourceProvider(runningContext, this, targetBentity));
                // 尽量避免使用成员变量，因为此时可能没有初始化
                expressionResource.Queriables.Set(DataItemResource.BuildGlobalName<Edata>(false, Id, KEY_TARGET));
            }
            return expressionResource;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);

            if (String.IsNullOrEmpty(SourcePrefix))
            {
                // 直接数据表查询方式
                targetBentity = runningContext.Service<IBentityService>().Get(EntityName);
            }
            else
            {
                // 已有数据源
                // 找到起始数据表，并根据关联关系找到目的表
                ExpressionResource parentExpressionResource = Parent.ExpressionResource;
                targetBentity = parentExpressionResource.GetBySourcePrefix(SourcePrefix).GetSpec<Bentity>();
                if (!String.IsNullOrEmpty(JoinPrefix))
                {
                    joinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, targetBentity.EntityName, JoinPrefix);
                    targetBentity = runningContext.Service<IBentityService>().Get(joinSequence.EndEntity.Name);
                }
            }

            TargetIndex = DataItemResource.Create<int>(false, Id, nameof(TargetIndex))
                .AddDisplayName((rc) => $"{ModelComment}{rc.Kernel.Resource.GetPropertyString(typeof(AbstractExistedEdataAction), nameof(TargetIndex))}");
            TargetTotalCount = DataItemResource.Create<int>(false, Id, nameof(TargetTotalCount))
                .AddDisplayName((rc) => $"{ModelComment}{rc.Kernel.Resource.GetPropertyString(typeof(AbstractExistedEdataAction), nameof(TargetTotalCount))}");

            ExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(TargetDataItemResource) }, new string[] { nameof(TargetIndex), nameof(TargetTotalCount) }));
        }

        #endregion

        #region 获取来源数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        protected bool TryGetSingle(IRunningContext runningContext, ExpressionContext expressionContext, out Edata source)
        {
            ICollection<Edata> sources = GetMultiple(runningContext, expressionContext);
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
        protected ICollection<Edata> GetMultiple(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return string.IsNullOrEmpty(SourcePrefix)
                         ? GetMultipleByDirectly(runningContext, expressionContext)
                         : GetMultipleByRelation(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private int GetUpperLimit(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            if (Expression.IsNullOrEmpty(UpperLimit))
            {
                return 0;
            }

            return UpperLimit.Evaluate<int>(runningContext, expressionContext);
        }

        /// <summary>
        /// 关系定位方式获取多数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetMultipleByRelation(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata sourceStart = expressionContext.VariableSources.Get<Edata>(runningContext, SourcePrefix);

            ICollection<Edata> results;
            if (String.IsNullOrEmpty(JoinPrefix))
            {
                results = new Edata[] { sourceStart };
            }
            else
            {
                results = new DataIslandInquiry(runningContext).GetJoinings(runningContext, sourceStart.DataKey, joinSequence);
            }

            int upperLimit = GetUpperLimit(runningContext, expressionContext);

            // 筛选条件为空的情况
            if (FilterCondition == null)
            {
                return Trim(results, upperLimit);
            }

            // 采用筛选条件来筛选
            List<Edata> filtered = new List<Edata>();
            foreach (Edata data in results)
            {
                if (FilterCondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    filtered.Add(data);
                    if (upperLimit > 0 && filtered.Count == upperLimit)
                    {
                        break;
                    }
                }
            }
            return filtered;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="upperLimt"></param>
        /// <returns></returns>
        private ICollection<Edata> Trim(ICollection<Edata> collection, int upperLimt)
        {
            if (upperLimt <= 0 || collection.Count <= upperLimt)
            {
                return collection;
            }

            List<Edata> results = new(upperLimt);
            foreach(Edata data in collection)
            {
                results.Add(data);
                if (results.Count == upperLimt)
                {
                    break;
                }
            }
            return results;
        }

        /// <summary>
        /// 直接查询方式（不通过数据岛）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetMultipleByDirectly(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ExpressionResource queryExpressionResource = new ExpressionResource(ExpressionResource);
            queryExpressionResource.Queriables.Set(TargetDataItemResource.GlobalName);
            int upperLimit = GetUpperLimit(runningContext, expressionContext);
            expressionContext = new ExpressionContext(expressionContext, queryExpressionResource);
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, false);
            if (Orders != null)
            {
                criteria.AddOrder(Orders);
            }
            criteria.Add(FilterCondition, true);

            if (upperLimit > 0 && upperLimit < int.MaxValue)
            {
                criteria.SetMaxResults(upperLimit);
            }

            return criteria.List();
        }

        #endregion
    }
}
