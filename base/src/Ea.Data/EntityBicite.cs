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
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8dd77403-909a-421e-92d6-ca46ad0ce661")] //0374d78d9a901e4292d6ca46ad0ce661
    public sealed class EntityBicite : EntityIdCite
    {
        private EntityBiciteItemCollection items;
        private IList<EntityField> fields;

        /// <summary>
        /// 
        /// </summary>
        public string LocalTargetFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField LocalTargetField
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityBiciteItemCollection Items
        {
            get { return items ??= new EntityBiciteItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] TargetTags
        {
            get;
            set;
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
            return fieldName == LocalIdFieldName || fieldName == LocalTargetFieldName;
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
                return Items.Contains((entitySicite).TargetEntityName);
            }

            EntityBicite entityBicite = (EntityBicite)other;

            foreach (EntityBiciteItem otherBiciteItem in entityBicite.Items)
            {
                if (Items.Contains(otherBiciteItem.TargetEntityName))
                {
                    return true;
                }
            }
            return CUtil.HasIntersection(TargetTags, entityBicite.TargetTags);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected override int GetTargetEntitySn(Edata data)
        {
            return data.GetInt32(LocalTargetField);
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
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected override bool HasTargetImpl(string entityName)
        {
            return Items.Contains(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="tagName"></param>
        /// <returns></returns>
        protected override bool HasIntersectionImpl(EntityConfigurator entityConfigurator, string tagName)
        {
            EntityTagManager tagManager = entityConfigurator.TagManager;
            foreach(EntityBiciteItem item in Items)
            {
                if (tagManager.Contains(tagName, item.TargetEntityName))
                {
                    return true;
                }
            }
            return CUtil.Contains(TargetTags, tagName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal override void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            base.Initialize(runningContext, entityConfigurator);
            LocalTargetField = Parent.Fields[LocalTargetFieldName];

            fields = new List<EntityField>(2) { LocalIdField, LocalTargetField }.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal override void PostInitialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            base.PostInitialize(runningContext, entityConfigurator);

            foreach (string targetEntityName in entityConfigurator.TagManager.GetEntityNames(TargetTags))
            {
                if (Items.Contains(targetEntityName))
                {
                    continue;
                }

                EntityBiciteItem item = new EntityBiciteItem();
                item.TargetEntityName = targetEntityName;
                item.FromTag = true;
                Items.Add(item);
            }

            Items.InternalInitialize(runningContext, entityConfigurator);
        }

        #region 分析标准表达式

        /// <summary>
        /// 分析标准表达式
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <param name="leftVariable"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightVariable"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        public static bool ParseStandard(EntityConfigurator configurator, ExpressionResource resource, Expression expression, out Expression leftVariable, out Expression leftValue, out Expression rightVariable, out Expression rightValue)
        {
            ArgumentValidation.CheckNull(nameof(configurator), configurator);
            ArgumentValidation.CheckNull(nameof(resource), resource);
            ArgumentValidation.CheckNull(nameof(expression), expression);

            leftVariable = null;
            leftValue = null;
            rightVariable = null;
            rightValue = null;

            AndExpression andExpression = expression as AndExpression;
            if (andExpression != null)
            {
                return ParseStandardAnd(configurator, resource, andExpression, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue);
            }

            OrExpression orExpression = expression as OrExpression;
            return orExpression != null && ParseStandardOr(configurator, resource, orExpression, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue);
        }

        /// <summary>
        /// 标准的and由两个Eq组成
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="resource"></param>
        /// <param name="andExpression"></param>
        /// <param name="leftVariable"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightVariable"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        private static bool ParseStandardAnd(EntityConfigurator configurator, ExpressionResource resource, AndExpression andExpression, ref Expression leftVariable, ref Expression leftValue, ref Expression rightVariable, ref Expression rightValue)
        {
            EqExpression left = andExpression.Left as EqExpression;
            EqExpression right = andExpression.Right as EqExpression;
            if (left == null || right == null)
            {
                return false;
            }

            leftVariable = left.Left;
            leftValue = left.Right;
            rightVariable = right.Left;
            rightValue = right.Right;
            return ParseStandard(configurator, resource, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue);
        }


        /// <summary>
        /// 标准的or由两个Ne组成
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="resource"></param>
        /// <param name="orExpression"></param>
        /// <param name="leftVariable"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightVariable"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        private static bool ParseStandardOr(EntityConfigurator configurator, ExpressionResource resource, OrExpression orExpression, ref Expression leftVariable, ref Expression leftValue, ref Expression rightVariable, ref Expression rightValue)
        {
            NeExpression left = orExpression.Left as NeExpression;
            NeExpression right = orExpression.Right as NeExpression;
            if (left == null || right == null)
            {
                return false;
            }

            leftVariable = left.Left;
            leftValue = left.Right;
            rightVariable = right.Left;
            rightValue = right.Right;
            return ParseStandard(configurator, resource, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="resource"></param>
        /// <param name="leftVariable"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightVariable"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        private static bool ParseStandard(EntityConfigurator configurator, ExpressionResource resource, ref Expression leftVariable, ref Expression leftValue, ref Expression rightVariable, ref Expression rightValue)
        {
            // 1234
            if (TryParseStandard(configurator, resource, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue))
            {
                return true;
            }

            // 1243
            Util.Exchange(ref rightVariable, ref rightValue);
            if (TryParseStandard(configurator, resource, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue))
            {
                return true;
            }

            // 2143
            Util.Exchange(ref leftVariable, ref leftValue);
            if (TryParseStandard(configurator, resource, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue))
            {
                return true;
            }

            // 2134
            Util.Exchange(ref rightVariable, ref rightValue);
            return TryParseStandard(configurator, resource, ref leftVariable, ref leftValue, ref rightVariable, ref rightValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="resource"></param>
        /// <param name="leftVariable"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightVariable"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        private static bool TryParseStandard(EntityConfigurator configurator, ExpressionResource resource, ref Expression leftVariable, ref Expression leftValue, ref Expression rightVariable, ref Expression rightValue)
        {
            // 类型必须相同，同为查询量或变数
            if (leftVariable.GetType() != rightVariable.GetType())
            {
                return false;
            }

            // 分析出表达式的变量名称
            VariableName leftVariableName, rightVariableName;
            if (!(VariableName.TryParse(leftVariable, out leftVariableName) && VariableName.TryParse(rightVariable, out rightVariableName)))
            {
                return false;
            }

            // 数据源和关系前缀必须相同
            if (!(leftVariableName.SourcePrefix == rightVariableName.SourcePrefix && leftVariableName.JoinPrefix == rightVariableName.JoinPrefix))
            {
                return false;
            }

            EntityField idField = EntityVariable.GetField(configurator, resource, leftVariableName);
            EntityField targetField = EntityVariable.GetField(configurator, resource, rightVariableName);
            if (!(idField.DataType is CombType))
            {
                Util.Exchange(ref idField, ref targetField);
            }

            if (!(idField.DataType is CombType && targetField.DataType is Int32Type))
            {
                return false;
            }

            EntityBicite bicite = null;
            foreach (EntityBicite item in idField.Parent.Bicites)
            {
                if (item.LocalIdField == idField && item.LocalTargetField == targetField)
                {
                    bicite = item;
                    break;
                }
            }

            if (bicite == null)
            {
                return false;
            }

            // 判断值类型
            return true;
        }

        #endregion

        #region 分析EntitySn表达式

        /// <summary>
        /// 分析EntitySn表达式
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="resource"></param>
        /// <param name="variable"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool ParseEntitySnStandard(EntityConfigurator configurator, ExpressionResource resource, Expression expression, out Expression variable, out Expression value)
        {
            if (expression is EqExpression eqExpression)
            {
                variable = eqExpression.Left;
                value = eqExpression.Right;
            }
            else
            {
                variable = null;
                value = null;
                return false;
            }

            // 12
            if (TryParseEntitySnStandard(configurator, resource, ref variable, ref value))
            {
                return true;
            }

            // 21
            Util.Exchange(ref variable, ref value);
            return TryParseEntitySnStandard(configurator, resource, ref variable, ref value);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="resource"></param>
        /// <param name="variable"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool TryParseEntitySnStandard(EntityConfigurator configurator, ExpressionResource resource, ref Expression variable, ref Expression value)
        {
            // 分析出表达式的变量名称
            VariableName variableName;
            if (!VariableName.TryParse(variable, out variableName))
            {
                return false;
            }

            EntityField field = EntityVariable.GetField(configurator, resource, variableName);

            if (field.DataType is not Int32Type)
            {
                return false;
            }

            EntityBicite bicite = null;
            foreach (EntityBicite item in field.Parent.Bicites)
            {
                if (item.LocalTargetField == field)
                {
                    bicite = item;
                    break;
                }
            }

            if (bicite == null)
            {
                return false;
            }

            // 判断值类型
            return true;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public Expression BuildEq(DataKey dataKey)
        {
            return Expression.And(VariableExpression.Eq(LocalIdFieldName, dataKey.Id), VariableExpression.Eq(LocalTargetFieldName, dataKey.EntitySn));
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
            return Expression.And(VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix, LocalIdFieldName), dataKey.Id),
                                         VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix, LocalTargetFieldName), dataKey.EntitySn));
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
            return Expression.And(VariableExpression.Ne(new VariableName(sourcePrefix, joinPrefix, LocalIdFieldName).FullName, dataKey.Id),
                                         VariableExpression.Ne(new VariableName(sourcePrefix, joinPrefix, LocalTargetFieldName).FullName, dataKey.EntitySn));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="citeName"></param>
        /// <returns></returns>
        public static EntityField CreateTargetField(string citeName)
        {
            return EntityField.Create(citeName + "Target", Int32Type.Default);
        }
    }
}