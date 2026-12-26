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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 补充线索字段：按目标字段与来源表达式的相等关系补充匹配目标
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("fc0f9933-7e39-4781-8b67-1c1aa7925901")]
    public sealed class DependentClueItem : SecondaryMetaModelWithCombIdentified
    {
        private AbstractNativeBfield targetBfield;
        private Expression targetCondition;

        /// <summary>
        /// 所属依存联动模型
        /// </summary>
        [XmlIgnore]
        public DependentComputing Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 目标线索字段名
        /// </summary>
        public string TargetBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 目标线索字段（运行时解析）
        /// </summary>
        [XmlIgnore]
        public AbstractNativeBfield TargetBfield
        {
            get { return targetBfield; }
        }

        /// <summary>
        /// 来源表达式（仅允许来源本表字段或字面量）
        /// </summary>
        public Expression SourceExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 来源表侦听字段
        /// </summary>
        [XmlIgnore]
        public IList<JoinField> SourceListenFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 设置目标线索字段（运行时解析）
        /// </summary>
        /// <param name="value"></param>
        internal void SetTargetBfield(AbstractNativeBfield value)
        {
            targetBfield = value;
        }

        /// <summary>
        /// 设置来源表侦听字段
        /// </summary>
        /// <param name="fields"></param>
        internal void SetSourceListenFields(IList<JoinField> fields)
        {
            SourceListenFields = fields;
        }

        /// <summary>
        /// 创建目标匹配条件
        /// </summary>
        /// <returns></returns>
        public Expression CreateTargetCondition()
        {
            if (targetCondition != null)
            {
                return targetCondition;
            }

            if (targetBfield == null || Parent == null || targetBfield.EntityFields.Count != 1 || Expression.IsNullOrEmpty(SourceExpression))
            {
                return null;
            }

            // 普通字段与单本地标识字段的引用字段均通过目标字段的实体字段构造“目标字段 == 来源表达式”
            targetCondition = targetBfield.EntityFields[0].BuildEq(Parent.TargetSourcePrefix, null, SourceExpression);
            return targetCondition;
        }

        /// <summary>
        /// 按目标字段类型对来源表达式求值并写入目标线索字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="expressionContext"></param>
        public void FillTarget(IRunningContext runningContext, Edata target, ExpressionContext expressionContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(target), target);
            ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);

            if (targetBfield == null || Expression.IsNullOrEmpty(SourceExpression))
            {
                return;
            }

            if (targetBfield is AbstractFieldBfield fieldBfield)
            {
                object result = SourceExpression.Evaluate(runningContext, expressionContext, fieldBfield.EntityField.DataType.NetType);
                target[fieldBfield.EntityFieldName] = result;
            }
            else if (targetBfield is AbstractIdCiteBfield idCiteBfield)
            {
                object result = SourceExpression.Evaluate(runningContext, expressionContext, typeof(object));
                if (result == null || result == DBNull.Value || (result is string text && String.IsNullOrEmpty(text)))
                {
                    target[idCiteBfield.EntityIdCite.LocalIdFieldName] = Comb.Empty;
                }
                else if (result is Comb comb)
                {
                    target[idCiteBfield.EntityIdCite.LocalIdFieldName] = comb;
                }
                else if (result is DataKey dataKey)
                {
                    target.SetDataKey(idCiteBfield.EntityIdCite, dataKey);
                }
                else
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_TargetValueTypeUnsupported, TargetBfieldName, result.GetType().Name));
                }
            }
            else if (targetBfield is IntCiteBfield intCiteBfield)
            {
                int result = SourceExpression.Evaluate<int>(runningContext, expressionContext);
                target[intCiteBfield.EntityIntCite.LocalIdFieldName] = result;
            }
        }

        /// <summary>
        /// 初始化线索项（运行时解析目标字段）
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            if (Parent == null)
            {
                throw new EaException(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_ParentRequired);
            }
            if (Parent.TargetBentity == null)
            {
                throw new MetaModelException(this, Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_ParentRequired);
            }
            if (String.IsNullOrEmpty(TargetBfieldName))
            {
                throw new MetaModelException(this, Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_TargetBfieldRequired);
            }
            if (Expression.IsNullOrEmpty(SourceExpression))
            {
                throw new MetaModelException(this, Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_SourceExpressionRequired);
            }

            Bfield bfield;
            try
            {
                bfield = Parent.TargetBentity.Get(TargetBfieldName);
            }
            catch (Exception ex)
            {
                throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_TargetBfieldInvalid, Parent.TargetEntityName, TargetBfieldName), ex);
            }

            targetBfield = bfield as AbstractNativeBfield;
            if (targetBfield == null)
            {
                throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_TargetBfieldNotSupported, TargetBfieldName, bfield == null ? String.Empty : bfield.GetType().Name));
            }

            ValidateTargetBfieldSupported();
            ValidateSourceExpression();
            SourceListenFields = JoinField.FindFields(runningContext, Parent.SourceSourcePrefix, Parent.SourceEntityName, SourceExpression, true).AsReadOnly();
        }

        /// <summary>
        /// 校验来源表达式只能引用来源本表字段或字面量
        /// </summary>
        private void ValidateSourceExpression()
        {
            Expression.ForEach(SourceExpression, expression =>
            {
                if (expression is VariableExpression variable)
                {
                    VariableName variableName = variable.VariableName;
                    bool isSource = Parent.SourceDataItemResource != null
                        && Parent.SourceDataItemResource.IsEquals(variableName.SourcePrefix, out _);
                    if (!isSource
                        || !String.IsNullOrEmpty(variableName.JoinPrefix)
                        || Parent.SourceBentity == null
                        || !Parent.SourceBentity.Entity.Fields.Contains(variableName.FieldName))
                    {
                        throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_SourceExpressionOnlySourceEntity, Parent.SourceEntityName, variableName.FullName));
                    }
                }
                else if (expression is ParameterExpression parameter)
                {
                    throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_SourceExpressionUnsupported, ParameterExpression.PREFIX + parameter.Name));
                }
            });
        }

        /// <summary>
        /// 校验目标字段是否支持作为补充线索字段
        /// </summary>
        private void ValidateTargetBfieldSupported()
        {
            if (targetBfield is AbstractFieldBfield || targetBfield is IntCiteBfield)
            {
                return;
            }

            AbstractIdCiteBfield idCiteBfield = targetBfield as AbstractIdCiteBfield;
            if (idCiteBfield != null && idCiteBfield.EntityIdCite is EntitySicite)
            {
                return;
            }

            throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_TargetBfieldNotSupported, TargetBfieldName, targetBfield.GetType().Name));
        }

        /// <summary>
        /// 上级元模型
        /// </summary>
        public override IMetaModel ParentModel
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            string sourceText = SourceExpression == null || SourceExpression.IsEmpty
                ? String.Empty
                : SourceExpression.GetDisplayPlain(runningContext, ExpressionResource);
            string targetText = TargetBfield == null
                ? (TargetBfieldName ?? String.Empty)
                : TargetBfield.GetDesigningDisplayName(runningContext);
            return String.Format("{0} → {1}", sourceText, targetText);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(DependentComputing.ClueItems), Id);
        }

        /// <summary>
        /// 分析模型的依赖情况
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

            Bfield targetBfieldModel = targetModel as Bfield;
            if (targetBfieldModel == null)
            {
                return (level, model);
            }

            // 目标线索字段被删除后线索项无法工作，属强依赖
            if (targetBfield != null
                && targetBfieldModel.Parent != null
                && targetBfield.Parent != null
                && targetBfieldModel.Parent.EntityName == targetBfield.Parent.EntityName
                && targetBfieldModel.Name == targetBfield.Name)
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            // 来源表达式中引用的字段属可断开依赖：调整表达式即可解除
            ExpressionResource expressionResource = ExpressionResource;
            if (expressionResource != null
                && !Expression.IsNullOrEmpty(SourceExpression)
                && targetBfieldModel.Contains(runningContext, expressionResource, SourceExpression))
            {
                return (MetaModelDependentLevel.Breakable, this);
            }

            return (level, model);
        }
    }
}
