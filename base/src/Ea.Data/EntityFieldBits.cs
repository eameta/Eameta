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
using System.Collections;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 实体表字段位数组
    /// </summary>
    public class EntityFieldBits
    {
        private readonly Entity entity;
        private readonly BitArray bits;

        private IList<string> fieldNamesCache;
        private IList<EntityField> fieldsCache;
        private IList<int> fieldIndexsCache;

        /// <summary>
        /// 实体表字段位数组
        /// </summary>
        /// <param name="entity"></param>
        public EntityFieldBits(Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(entity), entity);

            this.entity = entity;
            bits = new BitArray(entity.Fields.Count);
        }

        /// <summary>
        /// 实体表字段位数组
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="bits"></param>
        internal EntityFieldBits(Entity entity, BitArray bits)
        {
            this.entity = entity;
            this.bits = bits;
        }

        /// <summary>
        /// 
        /// </summary>
        private EntityFieldBits()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        internal virtual BitArray Bits
        {
            get { return bits; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual Entity Entity
        {
            get { return entity; }
        }

        #region 判断

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySicite"></param>
        /// <returns></returns>
        public virtual bool IsTrue(EntitySicite entitySicite)
        {
            ArgumentValidation.CheckNull(nameof(entitySicite), entitySicite);
            return bits[entitySicite.LocalIdField.Index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityBicite"></param>
        /// <returns></returns>
        public virtual bool IsTrue(EntityBicite entityBicite)
        {
            ArgumentValidation.CheckNull(nameof(entityBicite), entityBicite);
            return bits[entityBicite.LocalIdField.Index] || bits[entityBicite.LocalTargetField.Index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityIntCite"></param>
        /// <returns></returns>
        public virtual bool IsTrue(EntityIntCite entityIntCite)
        {
            ArgumentValidation.CheckNull(nameof(entityIntCite), entityIntCite);
            return bits[entityIntCite.LocalIdField.Index];
        }

        #region 指定的实体项集合是否有任一为真

        /// <summary>
        /// 指定的实体项集合是否有任一为真
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <returns></returns>
        public virtual bool IsAnyTrue(IEnumerable<string> fieldNames)
        {
            ArgumentValidation.CheckNull(nameof(fieldNames), fieldNames);
            foreach (string fieldName in fieldNames)
            {
                if (bits[entity.Fields[fieldName].Index])
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 指定的实体字段集合是否有任一为真
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <returns></returns>
        public virtual bool IsAnyTrue(params string[] fieldNames)
        {
            ArgumentValidation.CheckNull(nameof(fieldNames), fieldNames);

            if (fieldNames.Length == 0)
            {
                return false;
            }

            foreach (string fieldName in fieldNames)
            {
                EntityField field;
                if (!entity.Fields.TryGet(fieldName, out field))
                {
                    continue;
                }

                if (bits[field.Index])
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 指定的实体字段集合之外的项是否有任一为真，没指定实体字段时返回是否存在任意一项为真

        /// <summary>
        /// 指定的实体字段集合之外的项是否有任一为真，没指定实体字段时返回是否存在任意一项为真
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <returns></returns>
        public virtual bool IsOtherTrue(params string[] fieldNames)
        {
            if (fieldNames.Length == 0)
            {
                for (int i = 0; i < bits.Count; i++)
                {
                    if (bits.Get(i))
                    {
                        return true;
                    }
                }
                return false;
            }

            // 特殊处理1个字段的情况，提高效率
            if (fieldNames.Length == 1)
            {
                int fieldIndex = entity.Fields[fieldNames[0]].Index;
                for (int i = 0; i < bits.Count; i++)
                {
                    if (fieldIndex == i)
                    {
                        continue;
                    }

                    if (bits.Get(i))
                    {
                        return true;
                    }
                }
                return false;
            }

            // 特殊处理2个字段的情况，提高效率
            if (fieldNames.Length == 2)
            {
                int field1Index = entity.Fields[fieldNames[0]].Index,
                     field2Index = entity.Fields[fieldNames[1]].Index;
                for (int i = 0; i < bits.Count; i++)
                {
                    if (field1Index == i || field2Index == i)
                    {
                        continue;
                    }

                    if (bits.Get(i))
                    {
                        return true;
                    }
                }
                return false;
            }

            // 处理3个以上字段的情况
            int[] fieldIndexes = new int[fieldNames.Length];
            for(int i = 0; i < fieldIndexes.Length; i++)
            {
                fieldIndexes[i] = entity.Fields[fieldNames[i]].Index;
            }

            for (int i = 0; i < bits.Count; i++)
            {
                if (Contains(fieldIndexes, i))
                {
                    continue;
                }

                if (bits.Get(i))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldIndexes"></param>
        /// <param name="targetIndex"></param>
        /// <returns></returns>
// ReSharper disable ParameterTypeCanBeEnumerable.Local
        private static bool Contains(int[] fieldIndexes, int targetIndex)
// ReSharper restore ParameterTypeCanBeEnumerable.Local
        {
            foreach (int fieldIndex in fieldIndexes)
            {
                if (fieldIndex == targetIndex)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        /// <summary>
        /// 比较是否与目标具有任意相同项
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public virtual bool IsAnyAnd(EntityFieldBits target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);

            if (target.Entity != entity)
            {
                throw new ArgumentException(string.Format("Except {0}, but {1}.", entity.Name, target.Entity.Name));
            }

            // 注意这里要克隆当前版本，否则会造成当前数据被修改
            BitArray array = ((BitArray) bits.Clone()).And(target.Bits);
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i])
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 更新

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public virtual void Set(string fieldName, bool value)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            bits[entity.Fields[fieldName].Index] = value;
            ClearCache();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <param name="value"></param>
        public virtual void Set(EntityField field, bool value)
        {
            ArgumentValidation.CheckNull(nameof(field), field);
            bits[field.Index] = value;
            ClearCache();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="value"></param>
        public virtual void Set(IEnumerable<string> fieldNames, bool value)
        {
            ArgumentValidation.CheckNull(nameof(fieldNames), fieldNames);
            foreach (string fieldName in fieldNames)
            {
                bits[entity.Fields[fieldName].Index] = value;
            }
            ClearCache();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="value"></param>
        public virtual void Set(IEnumerable<EntityField> fields, bool value)
        {
            ArgumentValidation.CheckNull(nameof(fields), fields);
            foreach (EntityField field in fields)
            {
                bits[field.Index] = value;
            }
            ClearCache();
        }

        /// <summary>
        /// 设置所有项值
        /// </summary>
        /// <param name="value"></param>
        public virtual void SetAll(bool value)
        {
            foreach (EntityField field in Entity.Fields)
            {
                bits[field.Index] = value;
            }
            ClearCache();
        }

        /// <summary>
        /// 与 合并（合并到当前实例）
        /// </summary>
        /// <param name="target"></param>
        public virtual void And(EntityFieldBits target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);
            if (target.Entity != entity)
            {
                throw new ArgumentException(target.Entity.Name);
            }
            bits.And(target.Bits);
            ClearCache();
        }

        /// <summary>
        /// 或 合并
        /// </summary>
        /// <param name="target"></param>
        public virtual void Or(EntityFieldBits target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);
            if (target.Entity != entity)
            {
                throw new ArgumentException(target.Entity.Name);
            }
            bits.Or(target.Bits);
            ClearCache();
        }

        #endregion

        #region 获取字段集合

        /// <summary>
        /// 
        /// </summary>
        public virtual IList<string> GetFieldNames()
        {
            return fieldNamesCache ??= InnerGetFieldNames().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private List<string> InnerGetFieldNames()
        {
            List<string> fieldNames = new List<string>();
            foreach (EntityField entityField in entity.Fields)
            {
                if (bits.Get(entityField.Index))
                {
                    fieldNames.Add(entityField.Name);
                }
            }
            return fieldNames;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual IList<EntityField> GetFields()
        {
            return fieldsCache ??= InnerGetFields().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private List<EntityField> InnerGetFields()
        {
            List<EntityField> fields = new List<EntityField>();
            foreach (EntityField field in entity.Fields)
            {
                if (bits.Get(field.Index))
                {
                    fields.Add(field);
                }
            }
            return fields;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual IList<int> GetFieldIndexs()
        {
            return fieldIndexsCache ??= InnerGetFieldIndexs().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private List<int> InnerGetFieldIndexs()
        {
            List<int> fields = new List<int>();
            foreach (EntityField field in entity.Fields)
            {
                int fieldIndex = field.Index;
                if (bits.Get(fieldIndex))
                {
                    fields.Add(fieldIndex);
                }
            }
            return fields;
        }

        #endregion

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns></returns>
        public virtual EntityFieldBits Clone()
        {
            return new EntityFieldBits(entity, (BitArray) bits.Clone());
        }

        /// <summary>
        /// 
        /// </summary>
        private void ClearCache()
        {
            fieldNamesCache = null;
            fieldIndexsCache = null;
            fieldsCache = null;
        }

        /// <summary>
        /// 
        /// </summary>
        private String DebuggerInfo
        {
            get => CUtil.Join(GetFieldNames(), ", ");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual EntityFieldBits AsReadOnly()
        {
            return new ReadOnlyWrapper(this);
        }

        #region 只读包装

        /// <summary>
        /// 
        /// </summary>
        private sealed class ReadOnlyWrapper : EntityFieldBits
        {
            private readonly EntityFieldBits inner;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="inner"></param>
            public ReadOnlyWrapper(EntityFieldBits inner)
            {
                this.inner = inner;
            }

            /// <summary>
            /// 
            /// </summary>
            internal override BitArray Bits
            {
                get { return inner.Bits; }
            }

            /// <summary>
            /// 
            /// </summary>
            public override Entity Entity
            {
                get { return inner.Entity; }
            }

            #region 判断

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entitySicite"></param>
            /// <returns></returns>
            public override bool IsTrue(EntitySicite entitySicite)
            {
                return inner.IsTrue(entitySicite);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entityBicite"></param>
            /// <returns></returns>
            public override bool IsTrue(EntityBicite entityBicite)
            {
                return inner.IsTrue(entityBicite);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entityIntCite"></param>
            /// <returns></returns>
            public override bool IsTrue(EntityIntCite entityIntCite)
            {
                return inner.IsTrue(entityIntCite);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="fieldNames"></param>
            /// <returns></returns>
            public override bool IsAnyTrue(IEnumerable<string> fieldNames)
            {
                return inner.IsAnyTrue(fieldNames);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="fieldNames"></param>
            /// <returns></returns>
            public override bool IsAnyTrue(params string[] fieldNames)
            {
                return inner.IsAnyTrue(fieldNames);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="target"></param>
            /// <returns></returns>
            public override bool IsAnyAnd(EntityFieldBits target)
            {
                return inner.IsAnyAnd(target);
            }

            #endregion

            #region 获取字段集合

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override IList<string> GetFieldNames()
            {
                return inner.GetFieldNames();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override IList<EntityField> GetFields()
            {
                return inner.GetFields();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override IList<int> GetFieldIndexs()
            {
                return inner.GetFieldIndexs();
            }

            #endregion

            #region 更新

            /// <summary>
            /// 
            /// </summary>
            /// <param name="fieldNames"></param>
            /// <param name="value"></param>
            public override void Set(IEnumerable<string> fieldNames, bool value)
            {
                throw new NotSupportedException();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="fieldName"></param>
            /// <param name="value"></param>
            public override void Set(string fieldName, bool value)
            {
                throw new NotSupportedException();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="fields"></param>
            /// <param name="value"></param>
            public override void Set(IEnumerable<EntityField> fields, bool value)
            {
                throw new NotSupportedException();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="value"></param>
            public override void SetAll(bool value)
            {
                throw new NotSupportedException();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="target"></param>
            public override void And(EntityFieldBits target)
            {
                throw new NotSupportedException();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="target"></param>
            public override void Or(EntityFieldBits target)
            {
                throw new NotSupportedException();
            }

            #endregion

            /// <summary>
            /// 
            /// </summary>
            private new String DebuggerInfo
            {
                get => CUtil.Join(GetFieldNames(), ", ");
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override EntityFieldBits Clone()
            {
                return inner.Clone();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override EntityFieldBits AsReadOnly()
            {
                return this;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="obj"></param>
            /// <returns></returns>
            public override bool Equals(object obj)
            {
                return inner.Equals(obj);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override int GetHashCode()
            {
                return inner.GetHashCode();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override string ToString()
            {
                return inner.ToString();
            }
        }

        #endregion
    }
}