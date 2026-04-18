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
using System.Xml.Linq;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractFieldBfield : AbstractNativeBfield
    {
        private IList<EntityField> entityFields;
        private IList<EntityItem> entityItems;
        private BfieldChildAggregation childAggregation;
        private Expression editingDynamicCondition;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool HasEditingDynamicCondition()
        {
            return !Expression.IsNullOrEmpty(editingDynamicCondition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Expression GetEditingDynamicCondition()
        {
            return editingDynamicCondition;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField EntityField
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void SetInitialValue(Expression value)
        {
            base.SetInitialValue(value);

            if (EntityField == null || value is not ValueExpression valueExpression)
            {
                return;
            }

            EntityField.InitialValue = valueExpression.ObjectValue.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValueImpl(Edata data, object value)
        {
            data[EntityFieldName] = value;
        }

        /// <summary>
        /// 子表聚合
        /// </summary>
        public BfieldChildAggregation ChildAggregation
        {
            get { return childAggregation; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                childAggregation = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);

            if (EntityField != null)
            {
                segments.Add(EntityField.DataType.ToString());
                if (EntityField.Expression != null)
                {
                    segments.Add(EntityField.Expression.ToString());
                }
            }

            if (ChildAggregation != null)
            {
                segments.Add(String.Format("子表聚合: {0}", ChildAggregation.GetDesignPrompt(runningContext)));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public override bool IsLosslessCoping(AbstractNativeBfield target)
        {
            if (target is AbstractFieldBfield targetFieldBfield)
            {
                return EntityField.DataType.Equals(targetFieldBfield.EntityField.DataType);
            }
            return base.IsLosslessCoping(target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize( IRunningContext runningContext, BentityConfigurator configurator )
        {
            base.Initialize( runningContext, configurator );

            EntityField = Parent.Entity.Fields[EntityFieldName];
            entityFields = new List<EntityField>(new EntityField[] { EntityField }).AsReadOnly();
            entityItems = new List<EntityItem>().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.PostInitialize(runningContext, configurator);
            if (ChildAggregation != null && !ChildAggregation.IsEmpty)
            {
                ChildAggregation.InternalInitialize(runningContext, configurator);
            }

            editingDynamicCondition = Expression.And(EditingDynamicCondition,
                Expression.Not(SameAsParentPrecondition),
                Expression.Not(Formula?.Precondition),
                Expression.Not(ChildAggregation?.Precondition));
        }

        /// <summary>
        /// 
        /// </summary>
        public override void ValidateMetaModel()
        {
            base.ValidateMetaModel();

            if(string.IsNullOrEmpty(EntityFieldName))
            {
                throw new BentityException(Formatter.String(Resources.Ex_Ea_Data_AbstractFieldBfield_NullEntityFieldName, Name));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
        {
            return InnerFormat(runningContext, data[EntityFieldName], formatString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="targetBfield"></param>
        /// <param name="targetSourcePrefix"></param>
        /// <param name="targetJoinPrefix"></param>
        /// <returns></returns>
        public override Expression CreateEqCondition(string sourcePrefix, string joinPrefix, AbstractNativeBfield targetBfield, string targetSourcePrefix, string targetJoinPrefix)
        {
            AbstractFieldBfield targetFieldBfield = targetBfield as AbstractFieldBfield;
            if (targetFieldBfield == null)
            {
                throw new NotSupportedException(targetBfield.GetType().Name);
            }
            return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityFieldName)),
                                            new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetFieldBfield.EntityFieldName)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatchImpl(IRunningContext runningContext, IParameter parameter)
        {
            DataType dataType = parameter.GetDataType(runningContext);
            return dataType != null && dataType.IsMatched(EntityField.DataType);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override IList<EntityField> EntityFields
        {
            get { return entityFields; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override IList<EntityItem> EntityItems
        {
            get { return entityItems; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityItemName"></param>
        /// <returns></returns>
        public override bool ContainsEntityFieldOrItem(string entityItemName)
        {
            return EntityFieldName == entityItemName;
        }

        #region 克隆字段并加入目标表，加入目标表前调用

        /// <summary>
        /// 克隆字段并加入目标表，加入目标表前调用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetBentity"></param>
        /// <param name="targetBfield"></param>
        /// <param name="rename"></param>
        protected override void CloneToBeforeAdded(IRunningContext runningContext, Bentity targetBentity, Bfield targetBfield, string rename)
        {
            base.CloneToBeforeAdded(runningContext, targetBentity, targetBfield, rename);

            EntityField targetField = XmlUtil.Clone<EntityField>(runningContext.Kernel, EntityField);
            targetField.Name = rename ?? Name;
            targetBentity.Entity.Fields.Add(targetField);

            ((AbstractFieldBfield)targetBfield).EntityFieldName = targetField.Name;
        }

        #endregion

        #region 初始值

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        protected override void FillInitialValue(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
            base.FillInitialValue(runningContext, expressionContext, data);

            if (InitialValue != null)
            {
                data[EntityFieldName] = InitialValue.Evaluate(runningContext, expressionContext, EntityField.DataType.NetType);
            }

            if (Formula != null && Formula.Expression != null)
            {
                if (Formula.Precondition == null || Formula.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    data[EntityFieldName] = Formula.Expression.Evaluate(runningContext, expressionContext, EntityField.DataType.NetType);
                }
            }
        }

        #endregion

        #region 获取范例文本

        /// <summary>
        /// 获取范例文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            return runningContext.Kernel.Plain.Serialize(EntityField.DataType.DefaultValue);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="aggregateMethod"></param>
        /// <param name="fields"></param>
        /// <param name="items"></param>
        protected override void CreateForViewEntityItems(IRunningContext runningContext, string joinPrefix, AbstractNativeBfield bfield, AggregateMethod aggregateMethod, out EntityField[] fields, out EntityItem[] items)
        {
            EntityField field;
            if (bfield.Name == Name)
            {
                field = EntityField.Create(EntityField.Name, EntityField.DataType);
            }
            else
            {
                field = EntityField.Create(bfield.Name, EntityField.DataType);
            }

            VariableExpression variableExpression = new VariableName(null, joinPrefix, EntityField.Name).CreateVariable();
            switch (aggregateMethod)
            {
                case AggregateMethod.Sum:
                    field.Expression = new SumExpression(variableExpression);
                    break;

                case AggregateMethod.Average:
                    field.Expression = new AvgExpression(variableExpression);
                    break;

                case AggregateMethod.Max:
                    field.Expression = new MaxExpression(variableExpression);
                    break;

                case AggregateMethod.Min:
                    field.Expression = new MinExpression(variableExpression);
                    break;

                default:
                    field.Expression = variableExpression;
                    break;
            }

            AbstractFieldBfield fieldBfield = (AbstractFieldBfield)bfield;
            fieldBfield.EntityFieldName = field.Name;
            fields = new EntityField[] { field };
            items = new EntityItem[0];
        }
    }
}
