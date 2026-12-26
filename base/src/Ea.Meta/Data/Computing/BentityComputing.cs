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
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.Computing
{
    /// <summary>
    /// 表间联动模型基类
    /// </summary>
    [GuidAttribute("4f22a303-68d8-40f3-9c03-a4818f33b145")] //03a3224fd868f3409c03a4818f33b145
    public abstract class BentityComputing: PrimaryMetaModelWithCombIdentified, IByModule
    {
        /// <summary>
        /// 确保 computing 的触发、重算等联动操作处于事务中；不在事务中属于调用方误用，直接中断
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="message"></param>
        protected internal static void EnsureInTransaction(IRunningContext runningContext, string message)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (!runningContext.IsInTransaction)
            {
                throw new EaException(message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public const string DIR_SOURCE = "Source";
        /// <summary>
        /// 
        /// </summary>
        public const string DIR_TARGET = "Target";

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = @"Data\Computing\BentityComputing";

        private ExpressionResource expressionResource;

        /// <summary>
        /// 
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
        /// 
        /// </summary>
        [XmlIgnore]
        public string SourceSourcePrefix
        {
            get;
            private set;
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
        /// 只含来源数据的表达式资源
        /// </summary>
        [XmlIgnore]
        public ExpressionResource SourceExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 来源筛选条件
        /// </summary>
        public Expression SourceCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinFieldBits SourceListenFields { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string TargetEntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual Bentity TargetBentity { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string TargetSourcePrefix { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual DataItemResource TargetDataItemResource { get; private set; }

        /// <summary>
        /// 目标约束条件
        /// </summary>
        public virtual Expression TargetCondition { get; set; }

        /// <summary>
        /// 允许多目标
        /// </summary>
        public virtual bool EnableMultitarget { get; set; }

        /// <summary>
        /// 估值来源条件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public bool EvaluateSourceCondition(IRunningContext runningContext, Edata source)
        {
            if (SourceCondition == null || SourceCondition.IsEmpty)
            {
                return true;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(SourceSourcePrefix, source);
            return SourceCondition.Evaluate<bool>(runningContext, expressionContext);
        }

        /// <summary>
        /// 获取联动模型要输入的目标字段集合，即这些目标字段会被联动模型写入
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IList<Duality<Bfield, MetaModelKey>> GetTargetInputBfields(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            List<Duality<Bfield, MetaModelKey>> bfields = new List<Duality<Bfield, MetaModelKey>>();
            AddTargetInputBfields(runningContext, bfields);
            return bfields;
        }

        /// <summary>
        /// 计入联动模型要输入的目标字段到集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfields"></param>
        protected virtual void AddTargetInputBfields(IRunningContext runningContext, List<Duality<Bfield, MetaModelKey>> bfields)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            IBentityService bentityService = runningContext.Service<IBentityService>();
            SourceBentity = bentityService.Get(SourceEntityName);

            SourceExpressionResource = new ExpressionResource(base.ExpressionResource);

            SourceDataItemResource = DataItemResource.Create<Edata>(false, Id, DIR_SOURCE, DIR_SOURCE)
                .AddSpecs(SourceBentity.ToSpecs())
                .AddDisplayName(delegate { return Resources.TypeRes_Ea_Data_Computing_BentityComputing_SourceSourcePrefix; });
            SourceSourcePrefix = SourceDataItemResource.GlobalName;

            SourceExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] {nameof(SourceDataItemResource)}, null));

            expressionResource = new ExpressionResource(SourceExpressionResource);
            if (IsRunning || !String.IsNullOrEmpty(TargetEntityName))
            {
                TargetBentity = bentityService.Get(TargetEntityName);

                TargetDataItemResource = DataItemResource.Create<Edata>(false, Id, DIR_TARGET, DIR_TARGET)
                    .AddSpecs(TargetBentity.ToSpecs())
                    .AddDisplayName(delegate { return Resources.TypeRes_Ea_Data_Computing_BentityComputing_TargetSourcePrefix; });
                TargetSourcePrefix = TargetDataItemResource.GlobalName;

                expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] { nameof(TargetDataItemResource) }, null));
            }

            SourceListenFields = new JoinFieldBits(SourceBentity.Entity);
            if (!Expression.IsNullOrEmpty(SourceCondition))
            {
                VariableExpression.ForEach(SourceCondition, delegate(VariableExpression ve)
                    {
                        if (SourceDataItemResource.IsEquals(ve.VariableName.SourcePrefix, out _))
                        {
                            SourceListenFields.Add(runningContext, ve.VariableName.GetJoinFieldName());
                        }
                        return true;
                    });
            }
        }

        #endregion

        #region 生成触发器

        /// <summary>
        /// 生成触发器（供外部调用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="triggers"></param>
        internal void AddTriggersInternal(IRunningContext runningContext, ICollection<IDataTrigger> triggers)
        {
            AddTriggers(runningContext, triggers);
        }

        /// <summary>
        /// 生成触发器（实现）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="triggers"></param>
        protected virtual void AddTriggers(IRunningContext runningContext, ICollection<IDataTrigger> triggers)
        {
        }

        #endregion

        /// <summary>
        /// 包含来源的表达式上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computingId"></param>
        /// <param name="sourceEntityName"></param>
        /// <returns></returns>
        public static ExpressionResource CreateSourceExpressionResource(IRunningContext runningContext, Comb computingId, string sourceEntityName)
        {
            Bentity sourceBentity = runningContext.Service<IBentityService>().Get(sourceEntityName);
            ExpressionResource expressionResource = ExpressionResource.Create(runningContext, true);
            expressionResource.Providers.Add(new VariableExpressionResourceProvider(computingId, DIR_SOURCE, sourceBentity, DIR_SOURCE)
            {
                DisplayName = $"{Resources.TypeRes_Ea_Data_Computing_BentityComputing_SourceSourcePrefix}"
            });
            return expressionResource;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computingId"></param>
        /// <param name="sourceEntityName"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static ExpressionResource CreateTargetExpressionResource(IRunningContext runningContext, Comb computingId, string sourceEntityName, string targetEntityName)
        {
            Bentity sourceBentity = runningContext.Service<IBentityService>().Get(sourceEntityName);
            Bentity targetBentity = runningContext.Service<IBentityService>().Get(targetEntityName);
            ExpressionResource expressionResource = ExpressionResource.Create(runningContext, true);
            expressionResource.Providers.Add(new VariableExpressionResourceProvider(computingId, DIR_SOURCE, sourceBentity, DIR_SOURCE)
            {
                DisplayName = $"{Resources.TypeRes_Ea_Data_Computing_BentityComputing_SourceSourcePrefix}"
            });
            expressionResource.Providers.Add(new VariableExpressionResourceProvider(computingId, DIR_TARGET, targetBentity, DIR_TARGET)
            {
                DisplayName = $"{Resources.TypeRes_Ea_Data_Computing_BentityComputing_TargetSourcePrefix}"
            });
            return expressionResource;
        }

        /// <summary>
        /// 创建用于查询目标数据的查询接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public ICriteria CreateTargetCriteria(IRunningContext runningContext, Edata source)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(source), source);
            return CreateTargetCriteriaImpl(runningContext, source);
        }

        /// <summary>
        /// 创建用于查询目标数据的查询接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        protected virtual ICriteria CreateTargetCriteriaImpl(IRunningContext runningContext, Edata source)
        {
            // 用于查询目标数据的表达式上下文
            ExpressionResource expressionResource = new(ExpressionResource);
            expressionResource.Queriables.Set(TargetSourcePrefix);
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionResource, false);
            criteria.ExpressionContext.VariableSources.Set(SourceSourcePrefix, source);

            criteria.Add(TargetCondition, true);

            return criteria;
        }

        /// <summary>
        /// 获取影响到的所有目标数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public List<Edata> GetTargets(IRunningContext runningContext, Edata source)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ICriteria criteria = CreateTargetCriteria(runningContext, source);
            if (EnableMultitarget)
            {
                return criteria.List();
            }

            Edata target = criteria.UniqueResult();
            return target == null ? new List<Edata>() : target.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        Comb IByModule.GetModuleId(IRunningContext runningContext)
        {
            return SourceBentity == null ? Module.Unknow.Id : SourceBentity.Module.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, SourceEntityName, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(ModelComment))
            {
                return $"{SourceBentity.DisplayName.Get(runningContext)}→{TargetBentity.DisplayName.Get(runningContext)}";
            }
            else
            {
                return $"{SourceBentity.DisplayName.Get(runningContext)}→{TargetBentity.DisplayName.Get(runningContext)}:{ModelComment}";
            }
        }

        /// <summary>
        /// 创建排序器（不要保存排序器，用完即丢弃）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static IComparer<BentityComputing> CreateComparer(IRunningContext runningContext)
        {
            return new Comparer(runningContext);
        }

        #region 排序器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Comparer : IComparer<BentityComputing>
        {
            private readonly IRunningContext runningContext;

            public Comparer(IRunningContext runningContext)
            {
                this.runningContext = runningContext;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="computing1"></param>
            /// <param name="computing2"></param>
            /// <returns></returns>
            public int Compare(BentityComputing computing1, BentityComputing computing2)
            {
                int result = String.Compare(computing1.SourceBentity.DisplayName.Get(runningContext), computing2.SourceBentity.DisplayName.Get(runningContext));
                if (result != 0)
                {
                    return result;
                }

                result = String.Compare(computing1.ModelComment, computing2.ModelComment);
                if (result != 0)
                {
                    return result;
                }

                return string.Compare(((IPrimaryMetaModel)computing1).MetaPath, ((IPrimaryMetaModel)computing2).MetaPath);
            }
        }

        #endregion
    }
}
