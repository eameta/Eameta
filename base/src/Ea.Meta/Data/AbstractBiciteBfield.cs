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
using System.Text.Json;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(CombType), typeof(Int32Type))]
    public abstract class AbstractBiciteBfield : AbstractIdCiteBfield
    {
        private EntityBicite entityBicite;
        private IList<EntityField> entityFields;
        private IList<EntityItem> entityItems;

        /// <summary>
        /// 
        /// </summary>
        public EntityBicite EntityBicite
        {
            get { return entityBicite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override EntityCite EntityCite
        {
            get { return entityBicite; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EnableOrdering
        { 
            get => false;
            set {}
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValueImpl(Edata data, object value)
        {
            DataKey dataKey = (DataKey)(value ?? DataKey.Empty);
            data.SetDataKey(EntityBicite, dataKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Bentity[] GetCiteBentities(IRunningContext runningContext)
        {
            Bentity[] bentities = new Bentity[EntityBicite.Items.Count];
            int i = 0;
            foreach(EntityBiciteItem item in EntityBicite.Items)
            {
                bentities[i++] = runningContext.Service<IBentityService>().Get(item.TargetEntityName);
            }
            return bentities;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);

            if (EntityBicite != null)
            {
                if (EntityBicite.LocalIdField.Expression != null)
                {
                    segments.Add(EntityBicite.LocalIdField.Expression.ToString());
                }
                if (EntityBicite.LocalTargetField.Expression != null)
                {
                    segments.Add(EntityBicite.LocalTargetField.Expression.ToString());
                }

                List<string> tagsAndEntities = new List<string>();
                if (EntityBicite.TargetTags != null && EntityBicite.TargetTags.Length > 0)
                {
                    foreach (string tag in EntityBicite.TargetTags)
                    {
                        tagsAndEntities.Add($"#{tag}");
                    }
                }
                foreach (EntityBiciteItem biciteItem in EntityBicite.Items)
                {
                    if (!biciteItem.FromTag)
                    {
                        tagsAndEntities.Add(biciteItem.TargetEntityName);
                    }
                }
                segments.Add(string.Format("引用:{0}", CUtil.Join(tagsAndEntities, ",")));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize( IRunningContext runningContext, BentityConfigurator configurator )
        {
            base.Initialize( runningContext, configurator );

            entityBicite = Parent.Entity.Bicites[EntityCiteName];
            entityFields = new List<EntityField>(new EntityField[] { entityBicite.LocalIdField, entityBicite.LocalTargetField }).AsReadOnly();
            entityItems = new List<EntityItem>(new EntityItem[] { entityBicite }).AsReadOnly();
        }

        /// <summary>
        /// 实体列集合（顺序：主键列、实体sn）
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

            EntityField targetLocalIdField = XmlUtil.Clone<EntityField>(runningContext.Kernel, EntityBicite.LocalIdField);
            if (!string.IsNullOrEmpty(rename))
            {
                targetLocalIdField.Name = EntityBicite.CreateIdField(rename).Name;
            }
            else
            {
                targetLocalIdField.Name = EntityBicite.LocalIdFieldName;
            }
            targetEntity.Fields.Add(targetLocalIdField);

            EntityField targetLocalTargetField = XmlUtil.Clone<EntityField>(runningContext.Kernel, EntityBicite.LocalTargetField);
            if (!string.IsNullOrEmpty(rename))
            {
                targetLocalTargetField.Name = EntityBicite.CreateTargetField(rename).Name;
            }
            else
            {
                targetLocalTargetField.Name = EntityBicite.LocalTargetFieldName;
            }
            targetEntity.Fields.Add(targetLocalTargetField);

            EntityBicite targetBicite = XmlUtil.Clone<EntityBicite>(runningContext.Kernel, EntityBicite);
            targetBicite.Name = rename ?? EntityBicite.Name;
            targetBicite.LocalIdFieldName = targetLocalIdField.Name;
            targetBicite.LocalTargetFieldName = targetLocalTargetField.Name;
            targetEntity.Bicites.Add(targetBicite);

            ((AbstractBiciteBfield)targetBfield).EntityCiteName = targetBicite.Name;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public override bool IsLosslessCoping(AbstractNativeBfield target)
        {
            if (target is AbstractBiciteBfield targetBiciteBfield)
            {
                return EntityBicite.Items.IsSameTargets(targetBiciteBfield.EntityBicite.Items);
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
                return EntityBicite.Items.Contains(targetSiciteBfield.EntitySicite.TargetEntityName);
            }
            else if (target is AbstractBiciteBfield targetBiciteBfield)
            {
                return EntityBicite.Items.IsSameTargets(targetBiciteBfield.EntityBicite.Items);
            }
            else if (target is IdBfield idBfield)
            {
                return EntityBicite.Items.Contains(idBfield.Parent.EntityName);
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
                foreach(EntityBiciteItem biciteItem in EntityBicite.Items)
                {
                    return edataParameter.IsMatch(runningContext, runningContext.Service<IEntityService>().Configurator, biciteItem.TargetEntityName);
                }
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
                return new AndExpression(new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalIdFieldName)),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetIdBfield.EntityFieldName))),
                                                 new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalTargetFieldName)),
                                                                        ValueExpression.Create(targetIdBfield.Parent.Entity.Sn)));
            }

            AbstractSiciteBfield targetSiciteBfield = targetBfield as AbstractSiciteBfield;
            if (targetSiciteBfield != null)
            {
                return new AndExpression(new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalIdFieldName)),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetSiciteBfield.EntitySicite.LocalIdFieldName))),
                                                 new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalTargetFieldName)),
                                                                        ValueExpression.Create(targetSiciteBfield.TargetBentity.Entity.Sn)));
            }

            AbstractBiciteBfield targetBiciteBfield = targetBfield as AbstractBiciteBfield;
            if (targetBiciteBfield != null)
            {
                return new AndExpression(new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalIdFieldName)),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetBiciteBfield.EntityBicite.LocalIdFieldName))),
                                                 new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalTargetFieldName)),
                                                                        new VariableExpression(new VariableName(targetSourcePrefix, targetJoinPrefix, targetBiciteBfield.EntityBicite.LocalTargetFieldName))));
            }

            throw new NotSupportedException(targetBfield.GetType().Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public Expression CreateEqCondition(string sourcePrefix, string joinPrefix, DataKey dataKey)
        {
            return new AndExpression(new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalIdFieldName)),
                                                      new CombExpression(dataKey.Id)),
                                     new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityBicite.LocalTargetFieldName)),
                                                      new Int32Expression(dataKey.EntitySn)));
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
            DataKey targetDataKey = data.GetDataKey(EntityBicite);
            if (targetDataKey.IsEmpty)
            {
                return null;
            }

            Bentity targetBentity;
            if (runningContext.Service<IBentityService>().TryGet(targetDataKey.EntitySn, out targetBentity))
            {
                string token;
                if (Inquiry.TryGetToken(runningContext, targetDataKey, out token))
                {
                    return string.Format("{0}/{1}", targetBentity.DisplayName.Get(runningContext), token);
                }
                else
                {
                    return string.Format("{0}/{1}", targetBentity.DisplayName.Get(runningContext), "<无>");
                }
            }
            else
            {
                return "<无>";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected override void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
            base.AddCandidateExpressions(runningContext, expressions);
            expressions.Add(new DisplayNamedExpressions(runningContext.Kernel.Resource.GetString(UsualText.EmptyValue), CombExpression.Empty, Int32Expression.Zero));
        }

        #region 创建视图相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        protected override AbstractNativeBfield CreateForViewBfield(IRunningContext runningContext, string name)
        {
            BiciteBfield biciteBfield = new BiciteBfield();
            biciteBfield.Name = name ?? Name;
            return biciteBfield;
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
            EntityField targetField;
            EntityBicite bicite = new EntityBicite();
            if (bfield.Name == Name)
            {
                idField = EntityField.Create(EntityBicite.LocalIdFieldName, EntityBicite.LocalIdField.DataType);
                targetField = EntityField.Create(EntityBicite.LocalTargetFieldName, EntityBicite.LocalTargetField.DataType);
                bicite.Name = EntityBicite.Name;
            }
            else
            {
                idField = EntityBicite.CreateIdField(bfield.Name);
                targetField = EntityBicite.CreateTargetField(bfield.Name);
                bicite.Name = bfield.Name;
            }
            idField.Expression = new VariableName(null, joinPrefix, EntityBicite.LocalIdField.Name).CreateVariable();
            targetField.Expression = new VariableName(null, joinPrefix, EntityBicite.LocalTargetField.Name).CreateVariable();

            bicite.LocalIdFieldName = idField.Name;
            bicite.LocalTargetFieldName = targetField.Name;
            bicite.TargetTags = EntityBicite.TargetTags;

            foreach(EntityBiciteItem originalBiciteItem in EntityBicite.Items)
            {
                if (!originalBiciteItem.FromTag)
                {
                    EntityBiciteItem biciteItem = new EntityBiciteItem();
                    biciteItem.TargetEntityName = originalBiciteItem.TargetEntityName;
                    bicite.Items.Add(biciteItem);
                }
            }

            AbstractBiciteBfield biciteBfield = (AbstractBiciteBfield)bfield;
            biciteBfield.EntityCiteName = bicite.Name;

            fields = new EntityField[2];
            fields[0] = idField;
            fields[1] = targetField;
            items = new EntityItem[] { bicite };
        }

        #endregion

        #region AI分析类方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public override void ExportTurtle(IRunningContext runningContext, TextWriter writer)
        {
            base.ExportTurtle(runningContext, writer);

            writer.WriteLine($"meta:{GetFullName()} meta:polymorphicMapping [");
            writer.WriteLine("    a meta:PolymorphicMapping ;");
            writer.WriteLine($"    meta:idField meta:{EntityBicite.LocalIdFieldName} ;");
            writer.WriteLine($"    meta:targetField meta:{EntityBicite.LocalTargetFieldName} ;");

            writer.Write("meta:allowedTargets ");
            bool first = true;
            foreach(EntityBiciteItem item in EntityBicite.Items)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    writer.Write(", ");
                }
                writer.Write($"meta:{item.TargetEntityName}");
            }
            writer.WriteLine(" .");

            writer.WriteLine("] .");
            writer.WriteLine();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected override void ExportTurtleHeader(IRunningContext runningContext, TextWriter writer)
        {
            writer.WriteLine($"meta:Bfield_{Id} a meta:PolymorphicReferenceField ;");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected override void ExportAiJsonMore(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            base.ExportAiJsonMore(runningContext, writer);
            writer.WriteString(nameof(EntityBicite.LocalIdField), EntityBicite.LocalIdFieldName);
            writer.WriteString(nameof(EntityBicite.LocalTargetField), EntityBicite.LocalTargetFieldName);

            writer.WritePropertyName("Targets");
            writer.WriteStartArray();
            foreach (EntityBiciteItem item in EntityBicite.Items)
            {
                writer.WriteStringValue(item.TargetEntityName);
            }
            writer.WriteEndArray();
        }

        #endregion
    }
}
