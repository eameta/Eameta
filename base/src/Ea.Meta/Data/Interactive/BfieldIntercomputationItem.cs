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
using System.Runtime.InteropServices;
using Ea.Data.Expressive;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Guid("c7d57403-72ac-4e35-b91a-8c57d11b8a91")] //0374d5c7ac72354eb91a8c57d11b8a91
    public sealed class BfieldIntercomputationItem : SecondaryMetaModelWithCombIdentified
    {
        private BfieldIntercomputationItemFilling filling;

        private IBfieldIntercomputationSource parent;
        private BfieldIntercomputationItemCollection container;

        private JoinFieldBits filterConditionFieldBits;
        private JoinFieldBits fillingSourceFieldBits;
        private JoinFieldBits fillingTargetDependentFieldBits;

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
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
        /// 是否自动加载
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsAutoloading
        {
            get;
            set;
        }

        /// <summary>
        /// 自动加载筛选条件
        /// </summary>
        public Expression AutoloadingCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 装填前清空目标项
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool EmptyBeforeFilling
        {
            get;
            set;
        }

        /// <summary>
        /// 装填
        /// </summary>
        public BfieldIntercomputationItemFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                filling = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IBfieldIntercomputationSource Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        internal BfieldIntercomputationItemCollection Container
        {
            set { container = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractNativeBfield Bfield
        {
            get { return Parent?.Intercomputation?.Bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Remove()
        {
            container.Remove(Id);
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => Parent?.SourceExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(container.PropertyName, Id);
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Entity currentEntity = Parent.Intercomputation.Bentity.Entity;
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            ExpressionResource expressionResource = ExpressionResource;

            if (!Expression.IsNullOrEmpty(Precondition))
            {
                // 合并先决条件中的来源依赖字段
                Parent.Intercomputation.DependentFields.Merge(EntityVariable.GetFieldBits(entityConfigurator, expressionResource, Parent.Intercomputation.HostSourcePrefix, Precondition));
            }

            filterConditionFieldBits = Expression.IsNullOrEmpty(FilterCondition)
                                              ? new JoinFieldBits(currentEntity)
                                              : EntityVariable.GetFieldBits(entityConfigurator, expressionResource, Parent.Intercomputation.HostSourcePrefix, FilterCondition);
            // 合并筛选条件中的来源依赖字段
            Parent.Intercomputation.DependentFields.Merge(filterConditionFieldBits);

            if (Filling != null)
            {
                Filling.EnsureInitialized(runningContext);
                fillingTargetDependentFieldBits = new JoinFieldBits(currentEntity);
                fillingTargetDependentFieldBits.AddRange(null, Parent.Intercomputation.Bfield.EntityFields);
                fillingTargetDependentFieldBits.Merge(Filling.TargetDependentFieldBits);
                // 合并装填中的来源依赖字段
                Parent.Intercomputation.DependentFields.Merge(Filling.GetSourceFieldBits(runningContext, Parent.Intercomputation.HostSourcePrefix));
            }
            else
            {
                fillingSourceFieldBits = new JoinFieldBits(currentEntity);
            }
        }

        #endregion

        #region 修正当前数据

        /// <summary>
        /// 修正当前数据（不符合筛选条件时，清空值）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="updatedFields"></param>
        internal void InternalCorrect(IRunningContext runningContext, Edata current, EntityFieldBits updatedFields)
        {
            // 相关字段没有发生变化，不需要进行修正，提高效率
            if (updatedFields != null && !filterConditionFieldBits.EnsureRoot().Bits.IsAnyAnd(updatedFields))
            {
                return;
            }

            // 数据字段为空，不用修正
            if (Parent.Intercomputation.Bfield.IsEmpty(current))
            {
                return;
            }

            ExpressionResource expressionResource = ExpressionResource;
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, expressionResource);
            expressionContext.VariableSources.Set(Parent.Intercomputation.HostSourcePrefix, current);

            // 筛选表达式存在发散关系，采用查询方式来计算
            if (FilterCondition != null && EntityVariable.IsRadiant(runningContext, expressionResource, FilterCondition))
            {
                expressionResource.Queriables.Set(Parent.SourceSourcePrefix);
                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, false)
                    .Add(FilterCondition);
                Parent.ProcessSourceCriteria(runningContext, current, criteria);
                if (!criteria.Exists())
                {
                    Parent.Intercomputation.Bfield.Empty(current);
                }
                return;
            }

            // 无发散关系时，采用表达式估值计算方式
            Edata source;
            if (!Parent.TryGetSource(runningContext, current, out source))
            {
                // 无法获取来源数据时，清空数据
                Parent.Intercomputation.Bfield.Empty(current);
                return;
            }

            if (FilterCondition == null)
            {
                return;
            }

            // 估值
            expressionContext.VariableSources.Set(Parent.SourceSourcePrefix, source);
            if (!FilterCondition.Evaluate<bool>(runningContext, expressionContext))
            {
                Parent.Intercomputation.Bfield.Empty(current);
            }
        }

        #endregion

        #region 装填当前数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="updatedFields"></param>
        /// <param name="fillingSettings"></param>
        /// <returns></returns>
        internal bool InternalFilling(IRunningContext runningContext, Edata current, EntityFieldBits updatedFields, FillingSettings fillingSettings)
        {
            if (Filling == null || Filling.IsEmpty)
            {
                return false;
            }

            // 仅作为装填来源的当前数据是否发生变化时，才进行装填
            if (updatedFields != null && !fillingTargetDependentFieldBits.EnsureRoot().Bits.IsAnyAnd(updatedFields))
            {
                return false;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(Parent.Intercomputation.HostSourcePrefix, current);

            // 清空装填字段
            // 装填前，默认清空装填目标字段（因为每次条件变化而装填的字段不一样，清空可以避免不清空之前装填的数据导致脏数据）
            if (EmptyBeforeFilling)
            {
                Filling.Empty(runningContext, expressionContext, Parent.Intercomputation.HostSourcePrefix);
            }

            // 无装填来源数据（此为必须的数据）时，不进行装填
            Edata source;
            if (Parent.TryGetSource(runningContext, current, out source))
            {
                // 执行装填
                expressionContext.VariableSources.Set(Parent.SourceSourcePrefix, source);
                Filling.Fill(runningContext, expressionContext, fillingSettings);
            }

            if (current.IsUpdated())
            {
                return true;
            }

            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (Expression.IsNullOrEmpty(Precondition))
            {
                return runningContext.GetString(UsualText.Unconditional);
            }
            else
            {
                return Precondition.GetDisplayPlain(runningContext, ExpressionResource);
            }
        }
    }
}