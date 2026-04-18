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
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Participants
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("88667c03-1c4b-448c-a262-fa9274bbbe58")] //037c66884b1c8c44a262fa9274bbbe58
    public sealed class AnyParticipant: ManualActivityParticipant
    {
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
        /// 为空表示使用直接数据源
        /// </summary>
        [XmlIgnore]
        public JoinSequence SourceJoinSequence
        {
            get;
            private set;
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
        /// 目标表的数据资源（适合于查询方式和关系方式）
        /// </summary>
        [XmlIgnore]
        public ExpressionResource SourceQueryExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 数据表
        /// </summary>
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
            get;
            private set;
        }

        /// <summary>
        /// 字段名（引用表）
        /// </summary>
        public string SourceBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractIdCiteBfield SourceBfield1
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IdBfield SourceBfield2
        {
            get;
            private set;
        }

        /// <summary>
        /// 筛选条件
        /// </summary>
        public Expression SourceCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(SourceBentity.DisplayName.Get(runningContext));
            if (string.IsNullOrEmpty(SourceSourcePrefix) || SourceJoinSequence.IsEmpty)
            {
                builder.Append(":");
            }
            else
            {
                builder.Append("[").Append(JoinSequenceUtil.GetDisplayName(runningContext, SourceJoinSequence)).Append("]");
            }
            builder.Append(SourceBfield1?.DisplayName.Get(runningContext) ?? SourceBfield2?.DisplayName.Get(runningContext));

            if (!Expression.IsNullOrEmpty(SourceCondition))
            {
                builder.Append(',').Append(SourceCondition.GetDisplayPlain(runningContext, ExpressionResource));
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeImpl(IRunningContext runningContext)
        {
            if (String.IsNullOrEmpty(SourceSourcePrefix))
            {
                // 直接数据表查询方式
                SourceBentity = runningContext.Service<IBentityService>().Get(SourceEntityName);
            }
            else
            {
                // 已有数据源
                // 找到起始数据表，并根据关联关系找到目的表
                SourceBentity = Parent.ExpressionResource.GetBySourcePrefix(SourceSourcePrefix).GetSpec<Bentity>();
                if (String.IsNullOrEmpty(SourceJoinPrefix))
                {
                    SourceJoinSequence = new JoinSequence(SourceBentity.Entity);
                }
                else
                {
                    SourceJoinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, SourceBentity.EntityName, SourceJoinPrefix);
                    SourceBentity = runningContext.Service<IBentityService>().Get(SourceJoinSequence.EndEntity.Name);
                }
            }

            AbstractNativeBfield sourceBfield = SourceBentity.Fields.Get<AbstractNativeBfield>(SourceBfieldName);
            if (sourceBfield is AbstractIdCiteBfield)
            {
                SourceBfield1 = (AbstractIdCiteBfield)sourceBfield;
            }
            else
            {
                SourceBfield2 = (IdBfield)sourceBfield;
            }

            SourceDataItemResource = DataItemResource.Create<Edata>(false, Id, string.Empty, String.Empty)
                .AddSpecs(SourceBentity.ToSpecs())
                .AddDisplayName(new PlainMultilingualText("来源表"));
            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(SourceDataItemResource) }, null));

            SourceQueryExpressionResource = new ExpressionResource(ExpressionResource);
            SourceQueryExpressionResource.Queriables.Set(SourceDataItemResource.GlobalName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKeys"></param>
        /// <param name="activityInstance"></param>
        protected override void Evaluate(IRunningContext runningContext, List<DataKey> dataKeys, ActivityInstance activityInstance)
        {
            ExpressionContext expressionContext = activityInstance.CreateExpressionContext(runningContext);
            foreach (Edata source in GetSources(runningContext, expressionContext))
            {
                DataKey dataKey;
                if (SourceBfield1 != null)
                {
                    dataKey = source.GetDataKey(SourceBfield1.EntityIdCite);
                }
                else
                {
                    dataKey = source.DataKey;
                }
                if (!dataKeys.Contains(dataKey))
                {
                    dataKeys.Add(dataKey);
                }
            }
        }

        #region 获取数据源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private ICollection<Edata> GetSources(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return string.IsNullOrEmpty(SourceSourcePrefix)
                         ? GetDirectSources(runningContext, expressionContext)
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
            foreach (Edata data in results)
            {
                if (SourceCondition.Evaluate<bool>(runningContext, expressionContext))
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
        /// <returns></returns>
        private ICollection<Edata> GetDirectSources(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ExpressionContext queryExpressionContext = new ExpressionContext(expressionContext, SourceQueryExpressionResource);

            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(queryExpressionContext, true);
            criteria.Add(SourceCondition, true);
            return criteria.List();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionResource CreateConditionExpressionResource(IRunningContext runningContext)
        {
            return CreateConditionExpressionResource(runningContext, Parent, Id, SourceEntityName, out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activity"></param>
        /// <param name="participantId"></param>
        /// <param name="entityName"></param>
        /// <param name="variableGlobalName"></param>
        /// <returns></returns>
        public static ExpressionResource CreateConditionExpressionResource(IRunningContext runningContext, ManualActivity activity, Comb participantId, string entityName, out string variableGlobalName)
        {
            ExpressionResource expressionResource = new ExpressionResource(activity.ExpressionResource);

            Bentity bentity = runningContext.Service<IBentityService>().Get(entityName);
            VariableExpressionResourceProvider variableExpressionResourceProvider;
            expressionResource.Providers.Add(variableExpressionResourceProvider = new VariableExpressionResourceProvider(participantId, String.Empty, bentity));
            variableGlobalName = variableExpressionResourceProvider.VariableSourceGlobalName;
            expressionResource.Queriables.Set(variableExpressionResourceProvider.VariableSourceGlobalName);
            return expressionResource;
        }
    }
}
