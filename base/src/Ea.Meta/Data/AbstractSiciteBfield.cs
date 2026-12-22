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
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Ea.Authorization;
using Ea.Data.Expressive;
using Ea.Data.Interactive;
using Ea.Data.Operational;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(CombType))]
    public abstract class AbstractSiciteBfield : AbstractIdCiteBfield, ISingleCiteBfield
    {
        private EntitySicite entitySicite;
        private IList<EntityField> entityFields;
        private IList<EntityItem> entityItems;
        private Bentity targetBentity;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntitySicite EntitySicite
        {
            get { return entitySicite; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override EntityCite EntityCite
        {
            get { return entitySicite; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity TargetBentity
        {
            get { return targetBentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEntitySingleCite ISingleCiteBfield.SingleCite
        {
            get => entitySicite;
        }

        /// <summary>
        /// 目标表是否是树形表
        /// </summary>
        /// <returns></returns>
        public bool IsTree()
        {
            return targetBentity?.Entity.Tree != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValueImpl(Edata data, object value)
        {
            if (value is DataKey dataKey)
            {
                data.SetDataKey(EntitySicite, dataKey);
            }
            else
            {
                data[EntitySicite.LocalIdFieldName] = (Comb)(value ?? Comb.Empty);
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

            if (EntitySicite != null)
            {
                if (EntitySicite.LocalIdField.Expression != null)
                {
                    segments.Add(EntitySicite.LocalIdField.Expression.ToString());
                }

                segments.Add(String.Format("引用:{0}", TargetBentity.GetDesigningDisplayName(runningContext)));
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
            Comb targetId = data.GetComb(EntitySicite.LocalIdFieldName);
            string token;
            return Inquiry.TryGetToken(runningContext, EntitySicite.TargetEntityName, targetId, out token) ? token : null;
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

            EntityField targetLocalIdField = XmlUtil.Clone<EntityField>(runningContext.Kernel, EntitySicite.LocalIdField);
            if (!string.IsNullOrEmpty(rename))
            {
                targetLocalIdField.Name = EntitySicite.CreateIdField(rename).Name;
            }
            else
            {
                targetLocalIdField.Name = EntitySicite.LocalIdFieldName;
            }
            targetEntity.Fields.Add(targetLocalIdField);

            EntitySicite targetSicite = XmlUtil.Clone<EntitySicite>(runningContext.Kernel, EntitySicite);
            targetSicite.Name = rename ?? EntitySicite.Name;
            targetSicite.LocalIdFieldName = targetLocalIdField.Name;
            targetEntity.Sicites.Add(targetSicite);

            ((AbstractSiciteBfield)targetBfield).EntityCiteName = targetSicite.Name;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.Initialize(runningContext, configurator);

            entitySicite = Parent.Entity.Sicites[EntityCiteName];
            entityFields = new List<EntityField>(new EntityField[] {entitySicite.LocalIdField}).AsReadOnly();
            entityItems = new List<EntityItem>(new EntityItem[] {entitySicite}).AsReadOnly();
            targetBentity = configurator.Get(entitySicite.TargetEntityName);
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
        /// <param name="target"></param>
        /// <returns></returns>
        public override bool IsLosslessCoping(AbstractNativeBfield target)
        {
            if (target is AbstractSiciteBfield targetSiciteBfield)
            {
                return EntitySicite.TargetEntityName == targetSiciteBfield.EntitySicite.TargetEntityName;
            }
            return base.IsLosslessCoping(target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public override bool IsMatch(AbstractNativeBfield target)
        {
            if (target is AbstractSiciteBfield targetSiciteBfield)
            {
                return EntitySicite.TargetEntityName == targetSiciteBfield.EntitySicite.TargetEntityName;
            }
            else if (target is AbstractBiciteBfield biciteBfield)
            {
                return biciteBfield.EntityBicite.Items.Contains(EntitySicite.TargetEntityName);
            }
            else if (target is IdBfield idBfield)
            {
                return idBfield.Parent.EntityName == EntitySicite.TargetEntityName;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatchImpl(IRunningContext runningContext, IParameter parameter)
        {
            if (!base.IsMatchImpl(runningContext, parameter))
            {
                return false;
            }

            if (parameter is IEdataParameter edataParameter)
            {
                return edataParameter.IsMatch(runningContext, runningContext.Service<IEntityService>().Configurator, EntitySicite.TargetEntityName);
            }
            return false;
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
            IdBfield targetIdBfield = targetBfield as IdBfield;
            if (targetIdBfield != null)
            {
                return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntitySicite.LocalIdFieldName)),
                                                new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetIdBfield.EntityFieldName)));
            }

            AbstractSiciteBfield targetSiciteBfield = targetBfield as AbstractSiciteBfield;
            if (targetSiciteBfield != null)
            {
                return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntitySicite.LocalIdFieldName)),
                                                new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetSiciteBfield.EntitySicite.LocalIdFieldName)));
            }

            AbstractBiciteBfield targetBiciteBfield = targetBfield as AbstractBiciteBfield;
            if (targetBiciteBfield != null)
            {
                return new AndExpression(new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntitySicite.LocalIdFieldName)),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetBiciteBfield.EntityBicite.LocalIdFieldName))),
                                                 new EqExpression(ValueExpression.Create(EntitySicite.TargetEntity.Sn),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetBiciteBfield.EntityBicite.LocalTargetFieldName))));
            }

            throw new NotSupportedException(targetBfield.GetType().Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="targetDataId"></param>
        /// <returns></returns>
        public Expression CreateEqCondition(string sourcePrefix, string joinPrefix, Comb targetDataId)
        {
            return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntitySicite.LocalIdFieldName)), new CombExpression(targetDataId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected override void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
            base.AddCandidateExpressions(runningContext, expressions);
            expressions.Add(new DisplayNamedExpressions(runningContext.Kernel.Resource.GetString(UsualText.EmptyValue), CombExpression.Empty));
        }

        #region 简单获取数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected int GetMaxLimit(IRunningContext runningContext)
        {
            return Edata.MAX_RECORD_COUNT;
        }

        /// <summary>
        /// 获取符合条件的所有数据（有数量上限）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryOperation"></param>
        /// <returns></returns>
        public List<Edata> GetAll(IRunningContext runningContext, QueryOperation queryOperation)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(queryOperation), queryOperation);
            return GetAllImpl(runningContext, queryOperation);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryOperation"></param>
        /// <returns></returns>
        private List<Edata> GetAllImpl(IRunningContext runningContext, QueryOperation queryOperation)
        {
            ICriteria criteria = runningContext.Actuator<IDao>()
                        .CreateCriteria(EntitySicite.TargetEntityName, false);
            AddTreeOrders(criteria);
            queryOperation.ProcessCriteria(runningContext, Principal.Current, criteria, false);

            TargetBentity.Entity.AddDefaultOrders(criteria);

            criteria.SetMaxResults(GetMaxLimit(runningContext));
            return criteria.List();
        }

        /// <summary>
        /// 添加目标数据的排序：树形表按树形码排序，且排在默认排序之前
        /// </summary>
        /// <param name="criteria"></param>
        private void AddTreeOrders(ICriteria criteria)
        {
            if (IsTree())
            {
                criteria.AddOrder(Order.Asc(TargetBentity.Entity.Tree.TreecodeFieldName));
            }
        }

        /// <summary>
        /// 获取符合条件的所有数据（有数量上限）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryOperation"></param>
        /// <param name="citor">引用数据</param>
        /// <returns></returns>
        public List<Edata> GetAll(IRunningContext runningContext, QueryOperation queryOperation, Edata citor)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(queryOperation), queryOperation);
            ArgumentValidation.CheckNull(nameof(citor), citor);
            return GetAllImpl(runningContext, queryOperation, citor);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryOperation"></param>
        /// <param name="citor"></param>
        /// <returns></returns>
        private List<Edata> GetAllImpl(IRunningContext runningContext, QueryOperation queryOperation, Edata citor)
        {
            SiciteBfieldIntercomputation intercomputation;
            if (runningContext.Service<IBfieldIntercomputationService>().TryGet(Parent.EntityName, Name, out intercomputation))
            {
                BfieldIntercomputationItem intercomputationItem = intercomputation.NullSafeGetMatchItem(runningContext, citor);
                if (intercomputationItem == null || Expression.IsNullOrEmpty(intercomputationItem.FilterCondition))
                {
                    return GetAll(runningContext, queryOperation);
                }
                else
                {
                    ExpressionContext expressionContext = new ExpressionContext(null, intercomputation.SourceExpressionResource);
                    expressionContext.VariableSources.Set(intercomputation.HostSourcePrefix, citor);

                    // 筛选条件可能带发散关系（负向的一对多关系路径），会返回重复主键行：
                    // 结果用于构建 EdataForest 时重复键会抛异常，下拉也会出现重复选项
                    ICriteria criteria = runningContext.Actuator<IDao>()
                        .CreateCriteria(expressionContext, false)
                        .DistinctIfRadiant(true)
                        .Add(intercomputationItem.FilterCondition);

                    AddTreeOrders(criteria);
                    queryOperation.ProcessCriteria(runningContext, Principal.Current, criteria, false);

                    TargetBentity.Entity.AddDefaultOrders(criteria);

                    criteria.SetMaxResults(GetMaxLimit(runningContext));
                    return criteria.List();
                }
            }
            else
            {
                return GetAllImpl(runningContext, queryOperation);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryOperation"></param>
        /// <returns></returns>
        public IList<EdataTree> GetTrees(IRunningContext runningContext, QueryOperation queryOperation)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(queryOperation), queryOperation);
            return EnsureResults(GetAllImpl(runningContext, queryOperation));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryOperation"></param>
        /// <param name="citor"></param>
        /// <returns></returns>
        public IList<EdataTree> GetTrees(IRunningContext runningContext, QueryOperation queryOperation, Edata citor)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(queryOperation), queryOperation);
            ArgumentValidation.CheckNull(nameof(citor), citor);
            return EnsureResults(GetAllImpl(runningContext, queryOperation, citor));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private IList<EdataTree> EnsureResults(List<Edata> list)
        {
            EdataForest forest = new EdataForest(TargetBentity.Entity, list);
            return forest.Trees;
        }

        #endregion

        #region 创建视图相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        protected override AbstractNativeBfield CreateForViewBfield(IRunningContext runningContext, string name)
        {
            SiciteBfield bfield = new SiciteBfield();
            bfield.Name = name ?? Name;
            return bfield;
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
            EntitySicite sicite = new EntitySicite();
            if (bfield.Name == Name)
            {
                idField = EntityField.Create(EntitySicite.LocalIdFieldName, EntitySicite.LocalIdField.DataType);
                sicite.Name = EntitySicite.Name;
            }
            else
            {
                idField = EntitySicite.CreateIdField(bfield.Name);
                sicite.Name = bfield.Name;
            }
            idField.Expression = new VariableName(null, joinPrefix, EntitySicite.LocalIdField.Name).CreateVariable();

            sicite.LocalIdFieldName = idField.Name;
            sicite.TargetEntityName = EntitySicite.TargetEntityName;

            AbstractSiciteBfield siciteBfield = (AbstractSiciteBfield)bfield;
            siciteBfield.EntityCiteName = sicite.Name;

            fields = new EntityField[] { idField };
            items = new EntityItem[] { sicite };
        }

        #endregion

        #region AI分析类方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected override void ExportTurtleHeader(IRunningContext runningContext, TextWriter writer)
        {
            writer.WriteLine($"meta:{GetFullName()} a meta:ReferenceField ;");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected override void ExportTurtleMore(IRunningContext runningContext, TextWriter writer)
        {
            base.ExportTurtleMore(runningContext, writer);
            writer.WriteLine($"meta:references meta:{TargetBentity.EntityName} ;");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected override void ExportAiJsonMore(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            base.ExportAiJsonMore(runningContext, writer);
            writer.WriteString(nameof(TargetBentity), TargetBentity.EntityName);
        }

        #endregion
    }
}