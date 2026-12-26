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
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 子表装填项能力标记接口：要求填充容器支持子表装填
    /// </summary>
    public interface IChildBfieldFillingItem
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityFillingItem : SecondaryMetaModel
    {
        private BentityFilling parent;

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityFilling Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        internal bool EvaluatePrecondition(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return Precondition == null || Precondition.Evaluate<bool>(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ExpressionResource ExpressionResource => Parent.ExpressionResource;

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
        }

        #endregion

        #region 对指定来源数据表分析依赖的字段

        /// <summary>
        /// 对指定来源数据表分析依赖的字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        internal void InternalMergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            MergeSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            if (Precondition != null)
            {
                sourceFieldBits.Merge(EntityVariable.GetFieldBits(runningContext.Service<IEntityService>().Configurator, expressionResource, sourcePrefix, Precondition));
            }
        }

        /// <summary>
        /// 对指定来源数据表分析依赖的字段；基类默认保守合并来源表全部字段，精确类型覆写收窄
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        protected virtual void MergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            MergeAllSourceFieldBits(sourceFieldBits);
        }

        /// <summary>
        /// 合并表达式引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="expressions"></param>
        protected void MergeExpressionSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix, params Expression[] expressions)
        {
            if (sourceFieldBits == null || expressions == null || expressions.Length == 0)
            {
                return;
            }
            IEntityService entityService = runningContext.Service<IEntityService>();
            foreach (Expression expression in expressions)
            {
                if (!Expression.IsNullOrEmpty(expression))
                {
                    sourceFieldBits.Merge(EntityVariable.GetFieldBits(entityService.Configurator, expressionResource, sourcePrefix, expression));
                }
            }
        }

        /// <summary>
        /// 保守合并来源表全部根字段（无法静态确定来源范围的装填项使用）
        /// </summary>
        /// <param name="sourceFieldBits"></param>
        protected void MergeAllSourceFieldBits(JoinFieldBits sourceFieldBits)
        {
            if (sourceFieldBits == null || sourceFieldBits.Entity == null)
            {
                return;
            }
            sourceFieldBits.AddRange(new JoinSequence(sourceFieldBits.Entity), sourceFieldBits.Entity.Fields);
        }

        /// <summary>
        /// 保守合并目标表全部非标识、非 LOB 字段作为版本检查字段
        /// </summary>
        /// <param name="fieldNames"></param>
        protected void MergeAllTargetFieldBits(ICollection<string> fieldNames)
        {
            Bentity targetBentity = Parent == null ? null : Parent.TargetBentity;
            if (fieldNames == null || targetBentity == null || targetBentity.Entity == null)
            {
                return;
            }
            foreach (EntityField field in targetBentity.Entity.Fields)
            {
                if (field == targetBentity.Entity.IdField || field.IsLob)
                {
                    continue;
                }
                if (!fieldNames.Contains(field.Name))
                {
                    fieldNames.Add(field.Name);
                }
            }
        }

        /// <summary>
        /// 收集目标字段版本检查字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        internal void InternalCollectTargetCheckVersionFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            CollectTargetCheckVersionFieldNames(runningContext, fieldNames);
            MergeTargetExpressionFieldNames(runningContext, fieldNames, Precondition);
        }

        /// <summary>
        /// 收集目标读取字段；基类保守合并目标表全部非标识、非 LOB 字段，精确类型覆写收窄
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        protected virtual void CollectTargetReadFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            MergeAllTargetFieldBits(fieldNames);
        }

        /// <summary>
        /// 收集目标读取字段（内部入口）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        internal void InternalCollectTargetReadFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            CollectTargetReadFieldNames(runningContext, fieldNames);
        }

        /// <summary>
        /// 将目标表达式引用的目标根字段合并到版本检查字段集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        /// <param name="expressions"></param>
        protected void MergeTargetExpressionFieldNames(IRunningContext runningContext, ICollection<string> fieldNames, params Expression[] expressions)
        {
            if (Parent == null || Parent.TargetBentity == null || fieldNames == null || runningContext == null || expressions == null || expressions.Length == 0)
            {
                return;
            }
            JoinFieldBits bits = new JoinFieldBits(Parent.TargetBentity.Entity);
            IEntityService entityService = runningContext.Service<IEntityService>();
            foreach (Expression expression in expressions)
            {
                if (!Expression.IsNullOrEmpty(expression))
                {
                    bits.Merge(EntityVariable.GetFieldBits(entityService.Configurator, ExpressionResource, Parent.TargetSourcePrefix, expression));
                }
            }
            MergeJoinFieldRootNames(bits, fieldNames);
        }

        /// <summary>
        /// 使用自定义收集逻辑将目标根字段合并到版本检查字段集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        /// <param name="collect"></param>
        protected void MergeTargetFieldBits(IRunningContext runningContext, ICollection<string> fieldNames, Action<JoinFieldBits> collect)
        {
            if (Parent == null || Parent.TargetBentity == null || fieldNames == null || collect == null)
            {
                return;
            }
            JoinFieldBits bits = new JoinFieldBits(Parent.TargetBentity.Entity);
            collect(bits);
            MergeJoinFieldRootNames(bits, fieldNames);
        }

        /// <summary>
        /// 合并 JoinFieldBits 中的根实体字段名
        /// </summary>
        /// <param name="bits"></param>
        /// <param name="fieldNames"></param>
        protected static void MergeJoinFieldRootNames(JoinFieldBits bits, ICollection<string> fieldNames)
        {
            if (bits == null || fieldNames == null)
            {
                return;
            }
            foreach (JoinEntityFieldBits joinEntityFieldBits in bits)
            {
                if (!joinEntityFieldBits.JoinSequence.IsEmpty)
                {
                    continue;
                }
                foreach (EntityField field in joinEntityFieldBits.Bits.GetFields())
                {
                    if (!field.IsLob && !fieldNames.Contains(field.Name))
                    {
                        fieldNames.Add(field.Name);
                    }
                }
            }
        }

        /// <summary>
        /// 收集目标字段版本检查字段；基类默认保守返回目标表全部非标识、非 LOB 字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        protected virtual void CollectTargetCheckVersionFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            MergeAllTargetFieldBits(fieldNames);
        }

        #endregion

        #region 元模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return string.IsNullOrEmpty(ModelComment) ? base.InnerGetDesigningDisplayName(runningContext): ModelComment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityFilling.Items), Id);
        }

        #endregion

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

            // 先决条件中的字段引用属可断开依赖（调整先决条件即可解除）
            var (level3, model3) = GetExpressionDependant(runningContext, targetModel, ExpressionResource, Precondition);

            return Max((level, model), (level3, model3));
        }

        /// <summary>
        /// 分析装填项对字段的硬引用依赖
        /// <para>
        /// 字段被删除后装填项在初始化或装填阶段必然失败，只能通过删除装填项解除依赖，故属强依赖。
        /// </para>
        /// </summary>
        /// <param name="targetModel">被分析的模型</param>
        /// <param name="bfield">装填项硬引用的字段</param>
        /// <returns></returns>
        protected (MetaModelDependentLevel Level, IMetaModel Model) GetHardBfieldDependant(IMetaModel targetModel, Bfield bfield)
        {
            if (bfield == null || bfield.Parent == null)
            {
                return (MetaModelDependentLevel.None, this);
            }

            // 设计中与运行中的模型不是同一实例，故按「所属表名 + 字段名」比对
            if (targetModel is Bfield target && target.Parent != null
                && target.Parent.EntityName == bfield.Parent.EntityName
                && target.Name == bfield.Name)
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            return (MetaModelDependentLevel.None, this);
        }

        /// <summary>
        /// 分析表达式（含条件表达式、排序表达式）中对字段的引用
        /// <para>
        /// 字段被删除后只需调整表达式即可解除依赖，故属可断开依赖。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel">被分析的模型</param>
        /// <param name="expressionResource">表达式所处的表达式资源</param>
        /// <param name="expression">表达式</param>
        /// <returns></returns>
        protected (MetaModelDependentLevel Level, IMetaModel Model) GetExpressionDependant(IRunningContext runningContext, IMetaModel targetModel, ExpressionResource expressionResource, Expression expression)
        {
            // 装填项尚未初始化（如设计期刚新增）时表达式资源为空，此时无法分析，跳过即可
            if (expressionResource == null || Expression.IsNullOrEmpty(expression))
            {
                return (MetaModelDependentLevel.None, this);
            }

            if (targetModel is Bfield bfield && bfield.Contains(runningContext, expressionResource, expression))
            {
                return (MetaModelDependentLevel.Breakable, this);
            }

            return (MetaModelDependentLevel.None, this);
        }

        #endregion

        #region 收集来源数据，用于延迟装填时恢复现场

        /// <summary>
        /// 收集来源数据，用于延迟装填时恢复现场
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="results"></param>
        internal void CollectSourceValues(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary results)
        {
            CollectSourceValuesImpl(runningContext, expressionContext, results);
        }

        /// <summary>
        /// 收集来源数据，用于延迟装填时恢复现场
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="results"></param>
        protected virtual void CollectSourceValuesImpl(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary results)
        {
        }

        #endregion

        #region 装填

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        internal void InternalFill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings)
        {
            try
            {
                Fill(runningContext, expressionContext, targetName, settings);
            }
            catch(Exception ex)
            {
                throw new BentityFillingException($"Fail to fill item {GetType().Name} {GetDesigningDisplayName(runningContext)}.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="settings"></param>
        protected abstract void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings);

        #endregion

        #region 清空

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        internal void InternalEmpty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
        {
            Empty(runningContext, expressionContext, targetName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        protected abstract void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName);

        #endregion
    }
}