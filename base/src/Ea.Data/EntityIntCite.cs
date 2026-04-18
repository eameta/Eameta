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

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8ed77403-a983-4e50-bb97-259d1c009066")] //0374d78e83a9504ebb97259d1c009066
    public sealed class EntityIntCite: EntityCite, IEntitySingleCite
    {
        private EntityField localIdField;
        private Entity targetEntity;
        private IList<EntityField> fields;

        /// <summary>
        /// 
        /// </summary>
        public string LocalIdFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField LocalIdField
        {
            get { return localIdField; }
        }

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
        public Entity TargetEntity
        {
            get { return targetEntity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ICollection<EntityField> Fields => fields;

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
        /// <param name="target"></param>
        /// <returns></returns>
        protected override bool InnerIsCompatible(EntityItem target)
        {
            EntityField targetField = target as EntityField;
            if (targetField != null)
            {
                return targetField.IsCompatible(this);
            }

            EntityIntCite targetIntCite = target as EntityIntCite;
            if (targetIntCite != null)
            {
                return targetIntCite.TargetEntityName == TargetEntityName;
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected override bool HasTargetImpl(string entityName)
        {
            return TargetEntityName == entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal override void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            base.Initialize(runningContext, entityConfigurator);

            localIdField = Parent.Fields[LocalIdFieldName];
            targetEntity = entityConfigurator.Get(TargetEntityName);
            fields = new List<EntityField>() { localIdField }.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal DataIntKey InternalGetDataIntKey(Edata data)
        {
#if DEBUG
            Debug.AssertIsNotNull(data);
            Debug.Assert(data.EntityName == Parent.Name);
#endif
            return new DataIntKey(TargetEntity.Sn, data.GetInt32(LocalIdField));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression BuildEq(string sourcePrefix, string joinPrefix, int value)
        {
            return VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix, LocalIdFieldName), value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="citeName"></param>
        /// <returns></returns>
        public static EntityField CreateIdField(string citeName)
        {
            return EntityField.Create(citeName + "IntId", Int32Type.Default);
        }
    }
}
