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
using System.Data;
using Ea.Properties;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class DataType
    {
        private readonly DbType dbType;
        private readonly int length;
        private readonly byte precision;
        private readonly byte scale;
        private readonly bool lengthBased;
        private readonly bool precisionBased;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType"></param>
        protected DataType(DbType dbType)
        {
            this.dbType = dbType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType">数据类型</param>
        /// <param name="length">数据长度</param>
        protected DataType(DbType dbType, int length)
        {
            this.dbType = dbType;
            this.length = length;
            lengthBased = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType">数据类型</param>
        /// <param name="precision">数据精度</param>
        /// <param name="scale">小数位数</param>
        protected DataType(DbType dbType, byte precision, byte scale)
        {
            this.dbType = dbType;
            this.precision = precision;
            this.scale = scale;
            precisionBased = true;
        }

        /// <summary>
        /// 数据类型名称
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// 数据类型
        /// </summary>
        public DbType DbType
        {
            get { return dbType; }
        }

        /// <summary>
        /// 数据长度
        /// </summary>
        public int Length
        {
            get { return length; }
        }

        /// <summary>
        /// 精度
        /// </summary>
        public byte Precision
        {
            get { return precision; }
        }

        /// <summary>
        /// 小数位数
        /// </summary>
        public byte Scale
        {
            get { return scale; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsNumerical
        {
            get
            {
                return NetType == BaseTypeUtil.TypeInt32
                         || NetType == BaseTypeUtil.TypeDecimal
                         || NetType == BaseTypeUtil.TypeSingle
                         || NetType == BaseTypeUtil.TypeDouble;
            }
        }

        /// <summary>
        /// 基于精度的数据类型
        /// </summary>
        public virtual bool PrecisionBased
        {
            get { return precisionBased; }
        }

        /// <summary>
        /// 基于长度的数据类型
        /// </summary>
        public virtual bool LengthBased
        {
            get { return lengthBased; }
        }

        /// <summary>
        /// .NET数据类型
        /// </summary>
        public abstract Type NetType { get; }

        /// <summary>
        /// 是否是固定大小的数据类型
        /// </summary>
        public virtual bool IsFixedSize
        {
            get { return true; }
        }

        /// <summary>
        /// 获取数据类型的固定大小，不固定大小时返回零
        /// </summary>
        /// <returns></returns>
        public virtual int GetFixedSize()
        {
            return 0;
        }

        /// <summary>
        /// 数据类型的默认值
        /// </summary>
        public abstract object DefaultValue { get; }

        /// <summary>
        /// 
        /// </summary>
        public abstract object EmptyValue { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public virtual void Validate(object value)
        {
            if (value == null)
            {
                return;
            }

            Type valueType = value.GetType();
            if (valueType != NetType)
            {
                throw new ArgumentException(String.Format(Resources.Ex_Ea_Data_Primitive_DataType_ValidateFailure, NetType, valueType));
            }
        }

        #region 规范处理数据

        /// <summary>
        /// 规范处理数据
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public object Regular(object value)
        {
            if (value == null)
            {
                return null;
            }

            Type valueType = value.GetType();
            if (valueType != NetType)
            {
                // 特殊处理枚举类型
                if (valueType.IsEnum)
                {
                    switch (Type.GetTypeCode(NetType))
                    {
                        case TypeCode.Int32:
                            return (int)value;

                        case TypeCode.String:
                            return value.ToString();
                    }
                }
                else
                {
                    // DateTime / DateTimeOffset 之间不支持 Convert.ChangeType，单独处理（类型迁移过渡期）
                    if (value is DateTime dateTime && NetType == typeof(DateTimeOffset))
                    {
                        return RegularImpl(DateTimeUtil.ToDateTimeOffset(dateTime));
                    }
                    if (value is DateTimeOffset dateTimeOffset && NetType == typeof(DateTime))
                    {
                        return RegularImpl(dateTimeOffset.LocalDateTime);
                    }

                    try
                    {
                        return Convert.ChangeType(value, NetType);
                    }
                    catch(Exception ex)
                    {
                        throw new ArgumentException(String.Format(Resources.Ex_Ea_Data_Primitive_DataType_ValidateFailure, NetType, valueType), ex);
                    }
                }
                throw new ArgumentException(String.Format(Resources.Ex_Ea_Data_Primitive_DataType_ValidateFailure, NetType, valueType));
            }

            return RegularImpl(value);
        }

        /// <summary>
        /// 按指定的小数舍入方式规范处理数据（只有小数类型使用该参数，其它类型忽略）
        /// </summary>
        /// <param name="value"></param>
        /// <param name="rounding">小数舍入方式</param>
        /// <returns></returns>
        public virtual object Regular(object value, DecimalRounding rounding)
        {
            return Regular(value);
        }

        /// <summary>
        /// 规范处理数据
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual object RegularImpl(object value)
        {
            return value;
        }

        #endregion

        #region 是否实际值（即非边缘值）

        /// <summary>
        /// 是否实际值（即非边缘值）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool IsActual(object value)
        {
            return value != null && IsActualImpl(value);
        }

        /// <summary>
        /// 是否实际值（即非边缘值）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual bool IsActualImpl(object value)
        {
            return !object.Equals(EmptyValue, value);
        }

        #endregion

        /// <summary>
        /// 从字符串转移为对象
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public virtual object StringToObject(Kernel kernel, string text)
        {
            return kernel.Plain.Deserialize(NetType, text);
        }

        /// <summary>
        /// 是否匹配
        /// </summary>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public virtual bool IsMatched(DataType dataType)
        {
            return this == dataType || (dataType != null
                                                 && dataType.Name == Name
                                                 && dataType.LengthBased == LengthBased
                                                 && dataType.PrecisionBased == PrecisionBased);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            DataType target = obj as DataType;

            if (null == target)
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (Name != target.Name)
            {
                return false;
            }

            if (LengthBased)
            {
                return (DbType == target.DbType) && (Length == target.Length);
            }
            if (PrecisionBased)
            {
                return (DbType == target.DbType) && (Precision == target.Precision) && (Scale == target.Scale);
            }
            return (DbType == target.DbType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            int hash = Name.GetHashCode() ^ DbType.GetHashCode();

            if (LengthBased)
            {
                hash = hash ^ Length.GetHashCode();
            }
            else if (PrecisionBased)
            {
                hash = hash ^ Precision.GetHashCode() ^ Scale.GetHashCode();
            }
            return hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if (LengthBased)
            {
                return String.Concat(Name, Formatter.PAREN_OPEN, Length, Formatter.PAREN_CLOSE);
            }
            return PrecisionBased
                ? String.Concat(Name, Formatter.PAREN_OPEN, Precision, Formatter.COMMA, Scale, Formatter.PAREN_CLOSE)
                : Name;
        }
    }
}