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
using System.Diagnostics;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Data.Properties;
using Ea.Expressive;
using ProtoBuf;
using System.ComponentModel;
using System.Security.Permissions;
using System.Linq;
using Ea.Data.Primitive;

namespace Ea.Data
{
    /// <summary>
    /// 实体数据（由实体模型描述的数据）
    /// </summary>
    [DataItemResource]
    [DebuggerDisplay("{GetType().Name,nq} {" + nameof(EntityName) + ",nq} {" + nameof(EntitySn) + "} {" + nameof(Status) + ",nq}")]
    [TypeAbbreviation(nameof(Edata))]
    [ProtoContract]
    public sealed class Edata : IXCloneable, IVariableSource
    {
        /// <summary>
        /// 单次查询最大记录数限制（超过此数量的记录需要分批处理）
        /// </summary>
        public const int MAX_RECORD_COUNT = 999;

        [ProtoMember(1)]
        private EdataInternal _internal;
        [ProtoMember(2)]
        private int index;

        private Entity entity;
        private Dictionary<string, object> items;
        private Dictionary<string, Edata> joins;
        private EntityFieldBits updatedFields;

        /// <summary>
        /// 
        /// </summary>
        private Edata()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        internal Edata(Edata data)
        {
            entity = data.entity;
            _internal = data._internal.Clone();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public Edata(Entity entity)
            : this(entity, new EdataInternal(entity, DataStatus.New))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="status"></param>
        internal Edata(Entity entity, DataStatus status)
            : this(entity, new EdataInternal(entity, status))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="edataInternal"></param>
        internal Edata(Entity entity, EdataInternal edataInternal)
        {
#if DEBUG
            Debug.AssertIsNotNull(entity);
            Debug.AssertIsNotNull(edataInternal);
            Debug.Assert(entity.Name == edataInternal.EntityName);
#endif

            this.entity = entity;
            _internal = edataInternal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal EdataInternal GetInternal()
        {
            return _internal;
        }

        /// <summary>
        /// 实体名
        /// </summary>
        public string EntityName
        {
            get { return _internal.EntityName; }
        }

        /// <summary>
        /// 实体编号
        /// </summary>
        public int EntitySn
        {
            get { return _internal.EntitySn; }
        }

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus Status
        {
            get { return _internal.Status; }
            set { _internal.Status = value; }
        }

        /// <summary>
        /// 设置数据状态
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Edata SetStatus(DataStatus value)
        {
            Status = value;
            return this;
        }

        /// <summary>
        /// 已执行持久化
        /// </summary>
        public bool Saved
        {
            get { return _internal.Saved; }
            set { _internal.Saved = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Index
        {
            get { return index; }
            set { index = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal EdataInternal Internal
        {
            get { return _internal; }
        }

        /// <summary>
        /// 所属实体模型
        /// </summary>
        public Entity Entity
        {
            get
            {
                if (entity == null)
                {
                    throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_Edata_EntityIsNull, EntityName));
                }
                return entity;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get
            {
                if (Entity.HasIdField)
                {
                    return (Comb) this[Entity.IdField];
                }
                throw new NotSupportedException(EntityName);
            }
        }

        /// <summary>
        /// 唯一标识
        /// </summary>
        public DataKey DataKey
        {
            get { return new DataKey(EntitySn, Id); }
        }

        /// <summary>
        /// 设置标识
        /// </summary>
        /// <param name="id"></param>
        public void SetId(Comb id)
        {
            this[Entity.IdField] = id;
        }

        /// <summary>
        /// 
        /// </summary>
        public int IntId
        {
            get
            {
                if (Entity.HasIntIdField)
                {
                    return (int) this[Entity.IntIdField];
                }
                throw new NotSupportedException(EntityName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataIntKey DataIntKey
        {
            get { return new DataIntKey(EntitySn, IntId); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intId"></param>
        public void SetIntId(int intId)
        {
            this[Entity.IntIdField] = intId;
        }

        /// <summary>
        /// 获取标志
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetToken(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            // 直接获取标志
            if (Entity.HasTokenField)
            {
                return kernel.Plain.Serialize(this[Entity.TokenField]);
            }

            if (Entity.HasIdField)
            {
                return kernel.Plain.Serialize(this[Entity.IdField]);
            }

            return null;
        }

        /// <summary>
        /// 索引器，提供对数据类属性的通用存取方法
        /// </summary>
        public object this[string fieldName]
        {
            get { return this[Entity.Fields[fieldName]]; }
            set { this[Entity.Fields[fieldName]] = value; }
        }

        /// <summary>
        /// 索引器，提供对数据类属性的通用存取方法
        /// </summary>
        /// <param name="fieldIndex"></param>
        /// <returns></returns>
        public object this[int fieldIndex]
        {
            get { return this[Entity.Fields[fieldIndex]]; }
            set { this[Entity.Fields[fieldIndex]] = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal object this[EntityField field]
        {
            get
            {
                // 处理长文本的空引用作为空字符串处理的情况
                return _internal[field.Index] ?? field.DataType.EmptyValue;
            }
            set
            {
                object normalizedValue = NormalizeValue(field, value);
                SetValue(field, normalizedValue);

                // 同步存储字段：字段的值同步设置到关联字段（关联字段不可输入，见 BfieldInputableService）
                EntityField linkedField = field.LinkedField;
                if (linkedField != null)
                {
                    SetValue(linkedField, NormalizeLinkedValue(linkedField, normalizedValue));
                }
            }
        }

        /// <summary>
        /// 规范化字段值
        /// </summary>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static object NormalizeValue(EntityField field, object value)
        {
            if (value == null)
            {
                return field.Nullable ? null : field.InitialObjectValue;
            }

            if (field.DataType is StringType && !field.IsLob)
            {
                string valueString = (string)value;
                if (field.IsTrim)
                {
                    valueString = valueString.Trim();
                }
                if (field.CharInputFilter != null)
                {
                    valueString = field.FilterChars(valueString);
                }
                value = valueString;
            }

            return field.DataType.Regular(value, field.EffectiveRounding);
        }

        /// <summary>
        /// 计算同步存储字段的值（本地时间与绝对时间之间按本机时区互转）
        /// </summary>
        /// <param name="linkedField">同步存储的实体字段</param>
        /// <param name="value">源字段规范化后的值</param>
        /// <returns></returns>
        private static object NormalizeLinkedValue(EntityField linkedField, object value)
        {
            // 本地时间 → 绝对时间
            // 此处不能再用 Regular 规范化，否则 DateTimeOffsetType 会将时区偏移归零，无法再还原为本地时间
            if (value is DateTime dateTime && linkedField.DataType is DateTimeOffsetType)
            {
                return CreateDateTimeOffset(dateTime);
            }

            // 绝对时间 → 本地时间
            if (value is DateTimeOffset dateTimeOffset && linkedField.DataType is DateTimeType)
            {
                return NormalizeValue(linkedField, GetLocalDateTime(dateTimeOffset));
            }

            return NormalizeValue(linkedField, value);
        }

        /// <summary>
        /// 本地时间转换为绝对时间（按本机时区补偏移，超出 DateTimeOffset 值域时按零偏移）
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        private static DateTimeOffset CreateDateTimeOffset(DateTime dateTime)
        {
            try
            {
                return new DateTimeOffset(dateTime);
            }
            catch (ArgumentException)
            {
                return new DateTimeOffset(DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified), TimeSpan.Zero);
            }
        }

        /// <summary>
        /// 绝对时间转换为本地时间（超出 DateTime 值域时按零偏移取墙上时间）
        /// </summary>
        /// <param name="dateTimeOffset"></param>
        /// <returns></returns>
        private static DateTime GetLocalDateTime(DateTimeOffset dateTimeOffset)
        {
            try
            {
                return dateTimeOffset.LocalDateTime;
            }
            catch (ArgumentException)
            {
                return DateTime.SpecifyKind(dateTimeOffset.DateTime, DateTimeKind.Local);
            }
        }

        /// <summary>
        /// 设置字段值
        /// </summary>
        /// <param name="field"></param>
        /// <param name="value"></param>
        private void SetValue(EntityField field, object value)
        {
            try
            {
                _internal[field.Index] = value;
            }
            catch(Exception ex)
            {
                throw new EntityException($"Fail to set value of field {EntityName}.{field.Name}.", ex);
            }
        }

        #region 各种强类型取值

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <returns></returns>
        private T GetValue<T>(EntityField field)
        {
            try
            {
                object value = _internal[field.Index];
                if (value is T result)
                {
                    return result;
                }

                // 兼容 DateTime / DateTimeOffset 的存储类型与目标类型不一致（类型迁移过渡期）
                if (typeof(T) == typeof(DateTimeOffset) && value is DateTime dateTime)
                {
                    return (T)(object)DateTimeUtil.ToDateTimeOffset(dateTime);
                }
                if (typeof(T) == typeof(DateTime) && value is DateTimeOffset dateTimeOffset)
                {
                    return (T)(object)dateTimeOffset.LocalDateTime;
                }

                return (T)value;
            }
            catch(Exception ex)
            {
                throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_Edata_GetFieldValueFail, field.GetFullName()), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        private T GetValue<T>(string fieldName)
        {
            return GetValue<T>(entity.Fields[fieldName]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public Comb GetComb(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<Comb>(fieldName);
        }

        /// <summary>
        /// 字段是否已被显式设置过（区别于读取时返回 EmptyValue 的“从未设置”）
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public bool IsFieldSet(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return _internal[Entity.Fields[fieldName].Index] != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        internal Comb GetComb(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<Comb>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public string GetString(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<string>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        internal string GetString(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<string>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int GetInt32(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<int>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        internal int GetInt32(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<int>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public long GetInt64(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<long>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        internal long GetInt64(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<long>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public decimal GetDecimal(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<decimal>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        internal decimal GetDecimal(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<decimal>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public double GetDouble(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<double>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        internal double GetDouble(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<double>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public bool GetBoolean(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<bool>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        internal bool GetBoolean(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<bool>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DateOnly GetDate(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<DateOnly>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public DateOnly GetDate(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<DateOnly>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DateTime GetDateTime(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<DateTime>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public DateTime GetDateTime(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<DateTime>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DateTimeOffset GetDateTimeOffset(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<DateTimeOffset>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public DateTimeOffset GetDateTimeOffset(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<DateTimeOffset>(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public T GetEnum<T>(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return (T)Enum.ToObject(typeof(T), GetValue<int>(fieldName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public object GetEnum(Type enumType, string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(enumType), enumType);
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return Enum.ToObject(enumType, GetValue<int>(fieldName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idCite"></param>
        /// <returns></returns>
        public DataKey GetDataKey(EntityIdCite idCite)
        {
            ArgumentValidation.CheckNull(nameof(idCite), idCite);
            EntitySicite sicite = idCite as EntitySicite;
            return sicite != null ? GetDataKey(sicite) : GetDataKey((EntityBicite) idCite);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sicite"></param>
        /// <returns></returns>
        public DataKey GetDataKey(EntitySicite sicite)
        {
            ArgumentValidation.CheckNull(nameof(sicite), sicite);
            if (sicite.Parent.Sn != entity.Sn)
            {
                throw new CodeException(String.Format("{0} != {1}", sicite.Parent.Name, entity.Name));
            }
            return new DataKey(sicite.TargetEntity.Sn, GetValue<Comb>(sicite.LocalIdField));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bicite"></param>
        /// <returns></returns>
        public DataKey GetDataKey(EntityBicite bicite)
        {
            ArgumentValidation.CheckNull(nameof(bicite), bicite);
            if (bicite.Parent.Sn != entity.Sn)
            {
                throw new CodeException(String.Format("{0} != {1}", bicite.Parent.Name, entity.Name));
            }
            return new DataKey(GetValue<int>(bicite.LocalTargetField), GetValue<Comb>(bicite.LocalIdField));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intCite"></param>
        /// <returns></returns>
        public DataIntKey GetDataIntKey(EntityIntCite intCite)
        {
            ArgumentValidation.CheckNull(nameof(intCite), intCite);
            if (intCite.Parent.Sn != entity.Sn)
            {
                throw new CodeException(String.Format("{0} != {1}", intCite.Parent.Name, entity.Name));
            }
            return new DataIntKey(intCite.TargetEntity.Sn, GetValue<int>(intCite.LocalIdField));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public TimeOnly GetTime(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            return GetValue<TimeOnly>(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public TimeOnly GetTime(EntityField field)
        {
#if DEBUG
            Debug.AssertIsNotNull(field);
            Debug.Assert(field.Parent == entity);
#endif
            return GetValue<TimeOnly>(field);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DataStatus GetOriginalStatus()
        {
            return _internal.OriginalStatus;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Edata GetOriginal()
        {
            return new Edata(Entity, _internal.GetOriginal());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal object[] InternalGetValues()
        {
            return _internal.GetValues();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public object[] GetValues()
        {
            return (object[]) _internal.GetValues().Clone();
        }

        /// <summary>
        /// 获取字段数据的变化情况
        /// </summary>
        /// <param name="dirties">字段数据变化情况</param>
        /// <returns>是否有任何字段发生变化</returns>
        internal bool InternalTryGetDirties(out bool[] dirties)
        {
            return _internal.GetDirties(out dirties);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idCite"></param>
        /// <param name="dataKey"></param>
        public void SetDataKey(EntityIdCite idCite, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(idCite), idCite);
            EntityBicite bicite = idCite as EntityBicite;
            if (bicite != null)
            {
                SetDataKey(bicite, dataKey);
            }
            else
            {
                SetDataKey((EntitySicite)idCite, dataKey);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sicite"></param>
        /// <param name="dataKey"></param>
        public void SetDataKey(EntitySicite sicite, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(sicite), sicite);
            ArgumentValidation.CheckEqual(nameof(sicite.Parent.Name), EntityName, sicite.Parent.Name);
            if (!dataKey.IsEmpty)
            {
                if (sicite.TargetEntity.Sn != dataKey.EntitySn)
                {
                    throw new ArgumentException($"Sicite {sicite.Parent.Name}.{sicite.Name} cannot match this entity(sn={dataKey.EntitySn}).");
                }
            }

            _internal[sicite.LocalIdField.Index] = dataKey.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bicite"></param>
        /// <param name="dataKey"></param>
        public void SetDataKey(EntityBicite bicite, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(bicite), bicite);
            ArgumentValidation.CheckEqual(nameof(bicite.Parent.Name), EntityName, bicite.Parent.Name);
            if (!dataKey.IsEmpty)
            {
                if (!bicite.Items.Contains(dataKey.EntitySn))
                {
                    throw new ArgumentException($"Bicite {bicite.Parent.Name}.{bicite.Name} cannot includes this entity(sn={dataKey.EntitySn}).");
                }
            }

            _internal[bicite.LocalIdField.Index] = dataKey.Id;
            _internal[bicite.LocalTargetField.Index] = dataKey.EntitySn;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        public void SetValues(Edata source)
        {
            ArgumentValidation.CheckNull(nameof(source), source);
            ArgumentValidation.CheckEqual(nameof(source.EntityName), EntityName, source.EntityName);
            foreach(EntityField field in Entity.Fields)
            {
                this[field] = source[field];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public EdataTable ToTable()
        {
            EdataTable dt = new EdataTable(entity);
            dt.Add(this);
            return dt;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Edata> ToList()
        {
            List<Edata> results = new List<Edata>();
            results.Add(this);
            return results;
        }

        #region 补充项

        /// <summary>
        /// 是否存在补充项
        /// </summary>
        public bool HasItems
        {
            get { return items != null && items.Count > 0; }
        }

        /// <summary>
        /// 补充项
        /// </summary>
        public Dictionary<string, object> Items
        {
            get { return items ??= new Dictionary<string, object>(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGetItem<T>(string key, out T item)
        {
            ArgumentValidation.CheckNull(nameof(key), key);

            object objectItem;
            if (Items.TryGetValue(key, out objectItem))
            {
                item = (T) objectItem;
                return true;
            }

            item = default(T);
            return false;
        }

        #endregion

        #region 只读的正向的关联项

        /// <summary>
        /// 只读的正向的关联项，存放查询出的数据
        /// </summary>
        public Dictionary<string, Edata> Joins
        {
            get => joins ??= new Dictionary<string, Edata>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="createHandler"></param>
        /// <returns></returns>
        public Edata GetJoin(string joinPrefix, Func<Edata> createHandler)
        {
            Edata data;
            if (!Joins.TryGetValue(joinPrefix, out data))
            {
                Joins.Add(joinPrefix, data = createHandler());
            }
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public Edata GetJoin(string joinPrefix)
        {
            if (string.IsNullOrEmpty(joinPrefix))
            {
                return this;
            }

            Edata data;
            if (!Joins.TryGetValue(joinPrefix, out data))
            {
                throw new ArgumentException($"Cannot find joined data by \"{joinPrefix}\".");
            }
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public Edata GetJoin(IRunningContext runningContext, string joinPrefix)
        {
            if (string.IsNullOrEmpty(joinPrefix))
            {
                return this;
            }

            Edata data;
            if (Joins.TryGetValue(joinPrefix, out data))
            {
                return data;
            }

            JoinSequence joinSequence = JoinSequence.Parse(runningContext, EntityName, joinPrefix);
            data = joinSequence.InquiryFirst(runningContext, this, null);
            Joins.Add(joinPrefix, data);

            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGetJoin(string joinPrefix, out Edata data)
        {
            if (string.IsNullOrEmpty(joinPrefix))
            {
                data = this;
                return true;
            }
            return Joins.TryGetValue(joinPrefix, out data);
        }


        #endregion

        #region IXCloneable 成员

        object IXCloneable.Clone(CloneContext cloneContext, bool deepClone)
        {
            object clonedObject;
            if (cloneContext.TryGet(this, out clonedObject))
            {
                // 跳过已经进行过深度克隆的数据，避免循环克隆
                return clonedObject;
            }

            cloneContext.Register(this);
            Edata clone = Clone();

            if (!deepClone)
            {
                return clone;
            }

            // 深度克隆关联数据


            return clone;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return _internal.Hash; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsStatusChanged()
        {
            return _internal.IsStatusChanged();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsUpdated()
        {
            return _internal.IsUpdated();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public bool IsUpdated(string fieldName)
        {
            ArgumentValidation.CheckEmpty(nameof(fieldName), fieldName);
            return _internal.IsUpdated(Entity.Fields[fieldName].Index);
        }

        /// <summary>
        /// 指定字段（用位数组表示字段）是否发生更新
        /// </summary>
        /// <param name="bits"></param>
        /// <returns></returns>
        public bool IsUpdated(EntityFieldBits bits)
        {
            for (int i = 0; i < Entity.Fields.Count; i++)
            {
                if (bits.Bits.Get(i) && _internal.IsUpdated(i))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 指定字段（用位数组表示字段）是否发生更新
        /// </summary>
        /// <param name="fields"></param>
        /// <returns></returns>
        public bool IsUpdated(IEnumerable<EntityField> fields)
        {
            foreach (EntityField field in fields)
            {
                if (field.Parent != Entity)
                {
                    // 排除非本表字段
                    continue;
                }

                if (_internal.IsUpdated(field.Index))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 已更新实体字段集合
        /// </summary>
        public EntityFieldBits GetUpdatedFields()
        {
            if (updatedFields == null || updatedFields.Bits != _internal.Bits)
            {
                updatedFields = new EntityFieldBits(entity, _internal.Bits);
            }
            return updatedFields;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="itemNameValues"></param>
        public void BatchSet(Kernel kernel, IEnumerable<KeyValuePair<string, object>> itemNameValues)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            foreach (KeyValuePair<string, object> itemNameValue in itemNameValues)
            {
                EntityField field = Entity.Fields[itemNameValue.Key];
                object value = itemNameValue.Value;
                Type valueType = value.GetType();
                if (field.DataType.NetType == valueType)
                {
                    this[field] = value;
                }
                else if (valueType != typeof (string))
                {
                    this[field] = Convert.ChangeType(value, field.DataType.NetType);
                }
                else
                {
                    this[field] = kernel.Plain.Deserialize(field.DataType.NetType, (string) value);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Edata ClearHistory()
        {
            _internal.ClearHistory();
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Edata Clone()
        {
            return new Edata(this);
        }

        #region Json

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <param name="throwIfError"></param>
        public void LoadJson(Kernel kernel, JsonObject json, bool throwIfError)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(json), json);

            foreach(string itemName in json.Keys)
            {
                EntityField field;
                if (!Entity.Fields.TryGet(itemName, out field))
                {
                    continue;
                }

                try
                {
                    JsonValue jsonValue = json.Get<JsonValue>(itemName);
                    string valueString = jsonValue.Value.ToString();
                    object value = kernel.Plain.Deserialize(field.DataType.NetType, valueString);
                    this[field] = value;
                }
                catch
                {
                    if (throwIfError)
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public JsonArray ToJson(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            /* [
             *     entitySn,
             *     status,
             *     hash, // 数据Hash值
             *     idFieldName, // 无主键字段时为null
             *     tokenFieldName, // 无标识字段时为null
             *     values // 名称与值的字典
             * ]
             */
            return new JsonArray()
                .Add(Entity.Sn)
                .Add((int) Status)
                .Add(Hash)
                .Add(Entity.HasIdField ? Entity.IdField.Name : null)
                .Add(Entity.HasTokenField ? Entity.TokenField.Name : null)
                .Add(_internal.ToKeyValueJson(kernel, Entity));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public JsonObject ToKeyValueJson(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return _internal.ToKeyValueJson(kernel, Entity);
        }

        #endregion

        /// <summary>
        /// 获取更新数据的简单键值对象
        /// </summary>
        /// <returns></returns>
        public PlainDictionary Diff()
        {
            return _internal.Diff(entity);
        }

        /// <summary>
        /// 获取所有发生变化的非空数据标识（有引用模型对应）
        /// </summary>
        /// <param name="includeEmpty"></param>
        /// <returns></returns>
        public IEnumerable<DataKey> GetUpdatedDataKeys(bool includeEmpty)
        {
            EntityFieldBits _updatedFields = GetUpdatedFields();
            List<DataKey> dataKeys = new List<DataKey>();
            foreach (EntitySicite sicite in Entity.Sicites)
            {
                if (_updatedFields.IsTrue(sicite))
                {
                    DataKey dataKey = sicite.InternalGetDataKey(this);
                    if (includeEmpty || !dataKey.IsEmpty)
                    {
                        dataKeys.Add(dataKey);
                    }
                }
            }
            return dataKeys;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public PlainDictionary ToKeyValuePairs()
        {
            return _internal.ToKeyValuePairs(Entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="simpleTable"></param>
        /// <returns></returns>
        public SimpleTableRow ToSimpleTableRow(SimpleTable simpleTable)
        {
            ArgumentValidation.CheckNull(nameof(simpleTable), simpleTable);
            return new SimpleTableRow(simpleTable.Define, GetValues());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SimpleTableRow ToSimpleTableRow()
        {
            SimpleTable simpleTable = new SimpleTable(Entity.ToSimpleTableDefine());
            return new SimpleTableRow(simpleTable.Define, GetValues());
        }

        #region IVariableSource 成员

        /// <summary>
        /// 
        /// </summary>
        Comb IVariableSource.Id
        {
            get => Id;
        }

        /// <summary>
        /// 
        /// </summary>
        DataKey IVariableSource.DataKey
        {
            get => DataKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        object IVariableSource.GetItem(IRunningContext runningContext, VariableName variableName)
        {
            if (string.IsNullOrEmpty(variableName.JoinPrefix))
            {
                return this[variableName.FieldName];
            }

            if (DataKey.IsEmpty)
            {
                return null;
            }

            JoinSequence joinSequence = JoinSequence.Parse(runningContext, EntityName, variableName.JoinPrefix);
            ICollection<Edata> joinings = new DataIslandInquiry(runningContext).GetJoinings(runningContext, DataKey, joinSequence);
            if (joinings.Count == 0)
            {
                return null;
            }

            return CUtil.First<Edata>(joinings)[variableName.FieldName];
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            entity = runningContext.Service<IEntityService>().Get(EntityName);
        }

        #endregion

        #region 调试辅助信息

        /// <summary>
        /// 
        /// </summary>
        public string DebuggerDiff
        {
            get => _internal.InspectDiff(Entity);
        }

        /// <summary>
        /// 
        /// </summary>
        public string DebuggerCurrent
        {
            get => _internal.Inspect(Entity);
        }

        #endregion

        #region 数据岛相关方法

        /// <summary>
        /// 根据数据岛更新当前数据
        /// </summary>
        /// <param name="dataIsland"></param>
        /// <returns></returns>
        public void UpdateBy(IDataIsland dataIsland)
        {
            ArgumentValidation.CheckNull(nameof(dataIsland), dataIsland);

            DataIslandData dataIslandData;
            if (dataIsland.TryGet(DataKey, out dataIslandData))
            {
                UpdateBy(dataIslandData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIslandData"></param>
        public void UpdateBy(DataIslandData dataIslandData)
        {
            ArgumentValidation.CheckNull(nameof(dataIslandData), dataIslandData);

            Status = dataIslandData.DataStatus;
            foreach (KeyValuePair<string, object> item in dataIslandData)
            {
                this[item.Key] = item.Value;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        internal bool Equals(Edata target, IList<EntityField> fields)
        {
            if (target == null)
            {
                return false;
            }

            foreach (EntityField field in fields)
            {
                if (!Equals(_internal[field.Index], target._internal[field.Index]))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fields"></param>
        /// <returns></returns>
        internal int GetHashCode(IList<EntityField> fields)
        {
            int fieldCount = fields.Count;
            if (fieldCount <= 8)
            {
                return GetHashCode(fields, 0, fieldCount);
            }

            int hash = 0;
            for(int i = 0; i < fieldCount; i += 8)
            {
                if (i == 0)
                {
                    hash = GetHashCode(fields, i, 8);
                }
                else
                {
                    int length = (i + 8) < fieldCount ? 8 : fieldCount - i;
                    hash = HashCode.Combine(hash, GetHashCode(fields, i, length));
                }
            }
            return hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="start"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        private int GetHashCode(IList<EntityField> fields, int start, int length)
        {
            switch (length)
            {
                case 1:
                    return HashCode.Combine(_internal[fields[start].Index]);

                case 2:
                    return HashCode.Combine(_internal[fields[start].Index], _internal[fields[start + 1].Index]);

                case 3:
                    return HashCode.Combine(_internal[fields[start].Index], _internal[fields[start + 1].Index], _internal[fields[start + 2].Index]);

                case 4:
                    return HashCode.Combine(_internal[fields[start].Index], _internal[fields[start + 1].Index], _internal[fields[start + 2].Index], _internal[fields[start + 3].Index]);

                case 5:
                    return HashCode.Combine(_internal[fields[start].Index], _internal[fields[start + 1].Index], _internal[fields[start + 2].Index], _internal[fields[start + 3].Index],
                                            _internal[fields[start + 4].Index]);

                case 6:
                    return HashCode.Combine(_internal[fields[start].Index], _internal[fields[start + 1].Index], _internal[fields[start + 2].Index], _internal[fields[start + 3].Index],
                                            _internal[fields[start + 4].Index], _internal[fields[start + 5].Index]);

                case 7:
                    return HashCode.Combine(_internal[fields[start].Index], _internal[fields[start + 1].Index], _internal[fields[start + 2].Index], _internal[fields[start + 3].Index],
                                            _internal[fields[start + 4].Index], _internal[fields[start + 5].Index], _internal[fields[start + 6].Index]);

                case 8:
                    return HashCode.Combine(_internal[fields[start].Index], _internal[fields[start + 1].Index], _internal[fields[start + 2].Index], _internal[fields[start + 3].Index],
                                            _internal[fields[start + 4].Index], _internal[fields[start + 5].Index], _internal[fields[start + 6].Index], _internal[fields[start + 7].Index]);

                default:
                    throw new CodeException($"error length: {length}.");
            }
        }
    }
}