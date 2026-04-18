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
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8ed77403-0aa9-4bc8-b5d8-723524d07294")] //0374d78ea90ac84bb5d8723524d07294
    public sealed class EntitySicite : EntityIdCite, IEntitySingleCite
    {
        private IList<EntityField> fields;

        /// <summary>
        /// 
        /// </summary>
        public string TargetEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Entity TargetEntity
        {
            get;
            private set;
        }

        /// <summary>
        /// 目标表是否是树形表
        /// </summary>
        /// <returns></returns>
        public bool IsTree()
        {
            return TargetEntity?.Tree != null;
        }

        /// <summary>
        /// 是否是一对一关联（比如：衍生表中关联到来源表的引用单表就是一对一关联）
        /// </summary>
        public bool IsOneToOneJoin
        {
            get { return Parent.HasIdField && LocalIdField == Parent.IdField; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ICollection<EntityField> Fields => fields;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected override int GetTargetEntitySn(Edata data)
        {
            return TargetEntity.Sn;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected override bool IsIncludeFieldImpl(string fieldName)
        {
            return fieldName == LocalIdFieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected override bool HasTargetImpl(string entityName)
        {
            return entityName == TargetEntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="tagName"></param>
        /// <returns></returns>
        protected override bool HasIntersectionImpl(EntityConfigurator entityConfigurator, string tagName)
        {
            return entityConfigurator.TagManager.Contains(tagName, TargetEntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal override void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            base.Initialize(runningContext, entityConfigurator);

            if (string.IsNullOrEmpty(TargetEntityName))
            {
                throw new EntityException($"{runningContext.GetString(GetType())}“{Parent.Name}.{Name}”未指定目标表。");
            }

            TargetEntity = entityConfigurator.Get(TargetEntityName);
            fields = new List<EntityField>(1) { LocalIdField }.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        protected override bool HasSameTargetImpl(EntityIdCite other)
        {
            EntitySicite entitySicite = other as EntitySicite;
            if (entitySicite != null)
            {
                return entitySicite.TargetEntityName == TargetEntityName;
            }
            return ((EntityBicite) other).Items.Contains(TargetEntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        protected override bool InnerIsCompatible(EntityItem target)
        {
            EntityField targetField = target as EntityField;
            if (targetField != null)
            {
                return targetField.IsCompatible(this);
            }

            EntityIdCite targetIdCite = target as EntityIdCite;
            if (targetIdCite != null)
            {
                return HasSameTargetImpl(targetIdCite);
            }

            return false;
        }

        /// <summary>
        /// 创建正向关系片段
        /// </summary>
        /// <returns></returns>
        public JoinSegment CreatePositiveJoinSegment()
        {
            return new JoinSegment(false, Name, null, 0, null, this, null, null, Parent, TargetEntity);
        }

        /// <summary>
        /// 创建负向关系片段
        /// </summary>
        /// <returns></returns>
        public JoinSegment CreateNegativeJoinSegment()
        {
            return new JoinSegment(true, Name, null, 0, Parent.Name, this, null, null, Parent, TargetEntity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        public Expression BuildEq(string sourcePrefix, string joinPrefix, Comb dataId)
        {
            return VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix, LocalIdFieldName), dataId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public override Expression BuildEq(string sourcePrefix, string joinPrefix, DataKey dataKey)
        {
            return VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix, LocalIdFieldName), dataKey.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public Expression BuildEq(string sourcePrefix, string joinPrefix, Expression target)
        {
            return VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix, LocalIdFieldName), target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public override Expression BuildNe(string sourcePrefix, string joinPrefix, DataKey dataKey)
        {
            return VariableExpression.Ne(new VariableName(sourcePrefix, joinPrefix, LocalIdFieldName).FullName, dataKey.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        public Expression BuildTreeInclude(IRunningContext runningContext, string sourcePrefix, string joinPrefix, Comb dataId)
        {
            if (!IsTree())
            {
                throw new NotSupportedException($"“{GetFullName()}”的目标表不是树形表，不支持本方法。");
            }

            if (TargetEntity.Tree.Spread)
            {
                Entity spreadEntity = runningContext.Service<IEntityService>().Get(TargetEntity.Tree.GetSpreadEntityName());
                EntitySicite descendant = spreadEntity.Sicites[EntityTree.SPREAD_SICITE_DESCENDANT];
                EntitySicite current = spreadEntity.Sicites[EntityTree.SPREAD_SICITE_CURRENT];

                JoinSequence joinSequence = new JoinSequence(CreatePositiveJoinSegment(), descendant.CreateNegativeJoinSegment());

                return VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix + joinSequence.ToString(), current.LocalIdFieldName).FullName, dataId);
            }
            else
            {
                Edata data = Inquiry.Get(runningContext, TargetEntityName, dataId);
                string treecode = data.GetString(TargetEntity.Tree.TreecodeFieldName);
                VariableName variableName = new VariableName(sourcePrefix, joinPrefix + CreatePositiveJoinSegment().ToString(), TargetEntity.Tree.TreecodeFieldName);
                return new LikeExpression(variableName.CreateVariable(), LikeMatchMode.Start, treecode);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="citeName"></param>
        /// <param name="targetEntityName"></param>
        /// <param name="idFieldName"></param>
        /// <param name="skipCitingCheck"></param>
        /// <returns></returns>
        public static EntitySicite Create(string citeName, string targetEntityName, string idFieldName, bool skipCitingCheck)
        {
            EntitySicite sicite = new EntitySicite();
            sicite.Name = citeName;
            sicite.TargetEntityName = targetEntityName;
            sicite.LocalIdFieldName = idFieldName;
            sicite.SkipCitingCheck = skipCitingCheck;
            return sicite;
        }
    }
}