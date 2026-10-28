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
using Ea.Json;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Xml;
using Ea.UI;
using Antlr.Runtime.Tree;
using Ea.Data.Validating;
using Ea.Authentication;
using Ea.Data.Interactive;
using System.Xml.Linq;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Cite)]
    [XmlSerializable]
    [BfieldDataTypes(typeof(Int32Type))]
    [GuidAttribute("97d77403-1fa9-4b4a-978d-f24dfefe4028")] //0374d797a91f4a4b978df24dfefe4028
    public sealed class IntCiteBfield : AbstractCiteBfield, ISingleCiteBfield
    {
        private EntityIntCite entityIntCite;
        private IList<EntityField> entityFields;
        private IList<EntityItem> entityItems;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void SetInitialValue(Expression value)
        {
            base.SetInitialValue(value);

            if (EntityIntCite == null || value is not ValueExpression valueExpression)
            {
                return;
            }

            EntityIntCite.LocalIdField.InitialValue = valueExpression.ObjectValue.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityIntCite EntityIntCite
        {
            get { return entityIntCite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override EntityCite EntityCite
        {
            get { return entityIntCite; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity TargetBentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override TextAlign DefaultTextAlign
        {
            get { return TextAlign.Center; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEntitySingleCite ISingleCiteBfield.SingleCite
        {
            get => entityIntCite;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValueImpl(Edata data, object value)
        {
            if (value is DataIntKey dataIntKey)
            {
                data.SetIntId(dataIntKey.Id);
            }
            else
            {
                data[EntityIntCite.LocalIdFieldName] = (int)value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected override object GetValueImpl(Edata data)
        {
            return data.GetDataIntKey(EntityIntCite);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize( IRunningContext runningContext, BentityConfigurator configurator )
        {
            base.Initialize( runningContext, configurator );
            entityIntCite = Parent.Entity.IntCites[EntityCiteName];
            entityFields = new List<EntityField>(new EntityField[] { entityIntCite.LocalIdField }).AsReadOnly();
            entityItems = new List<EntityItem>(new EntityItem[] { entityIntCite }).AsReadOnly();
            TargetBentity = configurator.Get(entityIntCite.TargetEntityName);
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

            Entity targetEntity = targetBentity.Entity;

            EntityField targetLocalIdField = XmlUtil.Clone<EntityField>(runningContext.Kernel, EntityIntCite.LocalIdField);
            if (!string.IsNullOrEmpty(rename))
            {
                targetLocalIdField.Name = EntityIntCite.CreateIdField(rename).Name;
            }
            else
            {
                targetLocalIdField.Name = EntityIntCite.LocalIdFieldName;
            }
            targetEntity.Fields.Add(targetLocalIdField);

            EntityIntCite targetIntCite = XmlUtil.Clone<EntityIntCite>(runningContext.Kernel, EntityIntCite);
            targetIntCite.Name = rename ?? EntityIntCite.Name;
            targetIntCite.LocalIdFieldName = targetLocalIdField.Name;
            targetEntity.IntCites.Add(targetIntCite);

            ((IntCiteBfield)targetBfield).EntityCiteName = targetIntCite.Name;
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

            if (!Expression.IsNullOrEmpty(InitialValue))
            {
                int initialValue = InitialValue.Evaluate<int>(runningContext, expressionContext);
                data[EntityIntCite.LocalIdFieldName] = initialValue;
            }
        }

        #endregion

        #region 验证

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            if (!base.ValidateImpl(runningContext, data, silence))
            {
                return false;
            }

            if (!IsEmptiable)
            {
                int value = data.GetInt32(EntityIntCite.LocalIdFieldName);
                if (!EntityIntCite.TargetEntity.Validate(runningContext, GetFullDisplayName(runningContext), value, silence))
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);

            if (EntityIntCite != null)
            {
                if (EntityIntCite.LocalIdField.Expression != null)
                {
                    segments.Add(EntityIntCite.LocalIdField.Expression.ToString());
                }

                segments.Add(String.Format("引用:{0}", EntityIntCite.TargetEntity.Name));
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
            int intId = data.GetInt32(EntityIntCite.LocalIdFieldName);
            Edata target = IntIdUtil.NullSafeGetInternal(runningContext, EntityIntCite.TargetEntityName, intId);
            return target == null ? null : target.GetToken(runningContext.Kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        protected override void ProcessClientOptions(JsonObject root)
        {
            base.ProcessClientOptions(root);
            root.AddValue("TargetEntitySn", EntityIntCite.TargetEntity.Sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatchImpl(IRunningContext runningContext, IParameter parameter)
        {
            return parameter.GetDataType(runningContext) is Int32Type;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public override bool IsLosslessCoping(AbstractNativeBfield target)
        {
            if (target is IntCiteBfield targetIntCiteBfield)
            {
                return EntityIntCite.TargetEntityName == targetIntCiteBfield.EntityIntCite.TargetEntityName;
            }
            return base.IsLosslessCoping(target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected override void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
            base.AddCandidateExpressions(runningContext, expressions);
            Kernel kernel = runningContext.Kernel;

            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Min), ValueExpression.Create(int.MinValue)));
            if (TargetBentity.IsConstant)
            {
                // 字典为只读常量时，应全部嵌入，否则仅嵌入10个
                foreach(Edata data in IntIdUtil.GetAllInternal(runningContext, TargetBentity.EntityName, null, false, 0))
                {
                    expressions.Add(new DisplayNamedExpressions(data.GetToken(kernel), ValueExpression.Create(data.IntId)));
                }
            }
            else
            {
                // 否则至多仅嵌入99个
                foreach (Edata data in IntIdUtil.GetAllInternal(runningContext, TargetBentity.EntityName, null, false, 99))
                {
                    expressions.Add(new DisplayNamedExpressions(data.GetToken(kernel), ValueExpression.Create(data.IntId)));
                }
            }
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Max), ValueExpression.Create(int.MaxValue)));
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
            IntIdBfield targetIntIdBfield = targetBfield as IntIdBfield;
            if (targetIntIdBfield != null)
            {
                return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityIntCite.LocalIdFieldName)),
                                                new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetIntIdBfield.EntityFieldName)));
            }

            IntCiteBfield targetIntCiteBfield = targetBfield as IntCiteBfield;
            if (targetIntCiteBfield != null)
            {
                return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityIntCite.LocalIdFieldName)),
                                                new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetIntCiteBfield.EntityIntCite.LocalIdFieldName)));
            }

            AbstractInt32Bfield targetInt32Bfield = targetBfield as AbstractInt32Bfield;
            if (targetInt32Bfield != null)
            {
                return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityIntCite.LocalIdFieldName)),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetInt32Bfield.EntityFieldName)));
            }

            throw new NotSupportedException(targetBfield.GetType().Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="intId"></param>
        /// <returns></returns>
        public Expression CreateEqCondition(string sourcePrefix, string joinPrefix, int intId)
        {
            return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityIntCite.LocalIdFieldName)), new Int32Expression(intId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public List<Edata> GetAll(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return IntIdUtil.GetAllInternal(runningContext, EntityIntCite.TargetEntityName, null, this == TargetBentity.GroupBfield, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public List<Edata> GetAll(IRunningContext runningContext, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return IntIdUtil.GetAllInternal(runningContext, EntityIntCite.TargetEntityName, expression, this == TargetBentity.GroupBfield, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="citor">引用数据</param>
        /// <returns></returns>
        public List<Edata> GetAll(IRunningContext runningContext, Edata citor)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(citor), citor);

            IntCiteBfieldIntercomputation intercomputation;
            if(runningContext.Service<IBfieldIntercomputationService>().TryGet(Parent.EntityName, Name, out intercomputation))
            {
                BfieldIntercomputationItem intercomputationItem = intercomputation.NullSafeGetMatchItem(runningContext, citor);
                if (intercomputationItem == null || Expression.IsNullOrEmpty(intercomputationItem.FilterCondition))
                {
                    return GetAll(runningContext);
                }
                else
                {
                    ExpressionContext expressionContext = new ExpressionContext(null, intercomputation.SourceExpressionResource);
                    expressionContext.VariableSources.Set(intercomputation.HostSourcePrefix, citor);

                    ICriteria criteria = runningContext.Actuator<IDao>()
                        .CreateCriteria(expressionContext, false)
                        .Add(intercomputationItem.FilterCondition);

                    TargetBentity.Entity.AddDefaultOrders(criteria);

                    return criteria.List();
                }
            }
            else
            {
                return GetAll(runningContext);
            }
        }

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
            EntityField idField;
            EntityIntCite intCite = new EntityIntCite();
            if (bfield.Name == Name)
            {
                idField = EntityField.Create(EntityIntCite.LocalIdFieldName, EntityIntCite.LocalIdField.DataType);
                intCite.Name = EntityIntCite.Name;
            }
            else
            {
                idField = EntityIntCite.CreateIdField(bfield.Name);
                intCite.Name = bfield.Name;
            }
            idField.Expression = new VariableName(null, joinPrefix, EntityIntCite.LocalIdField.Name).CreateVariable();

            intCite.LocalIdFieldName = idField.Name;
            intCite.TargetEntityName = EntityIntCite.TargetEntityName;

            IntCiteBfield intCiteBfield = (IntCiteBfield)bfield;
            intCiteBfield.EntityCiteName = intCite.Name;

            fields = new EntityField[] { idField };
            items = new EntityItem[] { intCite };
        }
    }
}
