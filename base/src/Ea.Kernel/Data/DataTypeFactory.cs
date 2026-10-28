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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using Ea.Concurrent;
using Ea.Data.Primitive;
using Ea.Properties;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataTypeFactory
    {
        private readonly Dictionary<string, DataType> nameTypes = new Dictionary<string, DataType>();
        private readonly Dictionary<DbType, DataType> dbTypeMap = new Dictionary<DbType, DataType>();
        private readonly ConcurrentDictionary<string, DataType> unfixedSizeTypes = new ConcurrentDictionary<string, DataType>();
        private readonly Dictionary<Type, DataType> netTypeMap = new Dictionary<Type, DataType>();

        /// <summary>
        /// 
        /// </summary>
        public static readonly DataTypeFactory Instance = new DataTypeFactory();

        /// <summary>
        /// 
        /// </summary>
        private DataTypeFactory()
        {
            Register(BinaryType.Default);
            Register(BooleanType.Default);
            Register(ByteType.Default);
            
            Register(DateTimeType.Default, DbType.DateTime);
            Register(DateTimeOffsetType.Low);
            //Register(DateTimeOffset2Type.Default);
            Register(DateType.Default);
            Register(TimeType.Default);

            Register(DoubleType.Default);
            Register(DecimalType.Default);
            Register(CombType.Default);
            Register(Int16Type.Default);
            Register(Int32Type.Default);
            Register(Int64Type.Default);
            Register(SingleType.Default);

            Register(StringType.Default, DbType.AnsiString);
            Register(ObjectType.Default);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="otherDbTypes"></param>
        private void Register(DataType dataType, params DbType[] otherDbTypes)
        {
            nameTypes.Add(dataType.Name, dataType);
            dbTypeMap.Add(dataType.DbType, dataType);
            netTypeMap.Add(dataType.NetType, dataType);
            if (otherDbTypes.Length > 0)
            {
                foreach (DbType otherDbType in otherDbTypes)
                {
                    dbTypeMap.Add(otherDbType, dataType);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<Type> NetTypes
        {
            get { return netTypeMap.Keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeName"></param>
        /// <returns></returns>
        internal DataType Get(string typeName)
        {
            Debug.Assert(typeName != null);

            DataType dataType;

            // 固定大小的数据类型，可以直接从名字字典中获取
            if (nameTypes.TryGetValue(typeName, out dataType))
            {
                return dataType;
            }

            // 从非固定大小的数据类型缓存中获取
            return unfixedSizeTypes.GetOrAdd(typeName, delegate { return Create(typeName); });
        }

        /// <summary>
        /// 根据数据库数据类型及参数获取对应的数据类型
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="length"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        /// <returns></returns>
        public DataType Get(DbType dbType, int length, Byte precision, Byte scale)
        {
            DataType dataType;
            try
            {
                dataType = dbTypeMap[dbType];
            }
            catch (KeyNotFoundException ex)
            {
                throw new DataTypeException(Formatter.String(Resources.Ex_Ea_Data_DataTypeFactory_DbTypeNotSupport, dbType), ex);
            }

            ILengthBased lengthBased = dataType as ILengthBased;
            if (lengthBased != null)
            {
                return lengthBased.Create(length);
            }

            IPrecisionBased precisionBased = dataType as IPrecisionBased;
            return precisionBased != null ? precisionBased.Create(precision, scale) : dataType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="netType"></param>
        /// <param name="length"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        /// <returns></returns>
        public DataType Get(Type netType, int length, Byte precision, Byte scale)
        {
            DataType dataType;
            if (!netTypeMap.TryGetValue(netType, out dataType))
            {
                return ObjectType.Default;
            }

            ILengthBased lengthBased = dataType as ILengthBased;
            if (lengthBased != null)
            {
                return lengthBased.Create(length);
            }

            IPrecisionBased precisionBased = dataType as IPrecisionBased;
            return precisionBased != null ? precisionBased.Create(precision, scale) : dataType;
        }

        /// <summary>
        /// 根据实际值得出匹配的数据类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public DataType GetByValue(object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);

            Type netType = value.GetType();

            DataType dataType;
            if (!netTypeMap.TryGetValue(netType, out dataType))
            {
                return ObjectType.Default;
            }

            ILengthBased lengthBased = dataType as ILengthBased;
            if (lengthBased != null)
            {
                if (netType == typeof(string))
                {
                    return lengthBased.Create(((string)value).Length);
                }
                else if (netType == typeof(DateTime))
                {
                    return DateTimeType.Default;
                }
                else if (netType == typeof(DateTimeOffset))
                {
                    // 默认用最高精度
                    return DateTimeOffsetType.High;
                }
                else
                {
                    return lengthBased.Create(((Array)value).Length);
                }
            }

            IPrecisionBased precisionBased = dataType as IPrecisionBased;
            if (precisionBased != null)
            {
                decimal decimalValue = (decimal)value;
                return precisionBased.Create(decimalValue.GetPrecision(), decimalValue.GetScale());
            }

            return dataType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="netType"></param>
        /// <returns></returns>
        public DataType GetDefault(Type netType)
        {
            return netTypeMap[netType];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeFullName"></param>
        /// <returns></returns>
        private DataType Create(string typeFullName)
        {
            string typeName;
            int length;
            byte precision, scale;
            TypeStyle typeStyle;
            try
            {
                typeStyle = Split(typeFullName, out typeName, out length, out precision, out scale);
            }
            catch (Exception ex)
            {
                throw new DataTypeException(Formatter.String(Resources.Ex_Ea_Data_DataTypeFactory_InvalidTypeFullName, typeFullName), ex);
            }

            switch (typeStyle)
            {
                case TypeStyle.LengthBased:
                    return ((ILengthBased)nameTypes[typeName]).Create(length);
                case TypeStyle.PrecisionBased:
                    return ((IPrecisionBased)nameTypes[typeName]).Create(precision, scale);
                default:
                    throw new DataTypeException(Formatter.String(Resources.Ex_Ea_Data_DataTypeFactory_InvalidTypeFullName, typeFullName));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeFullName"></param>
        /// <param name="typeName"></param>
        /// <param name="length"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        /// <returns></returns>
        private static TypeStyle Split(string typeFullName, out string typeName, out int length, out byte precision, out byte scale)
        {
            int openParenIndex = typeFullName.IndexOf('(');
            if (openParenIndex < 0)
            {
                typeName = typeFullName;
                length = 0;
                precision = 0;
                scale = 0;
                return TypeStyle.FixedSize;
            }

            if (typeFullName[typeFullName.Length - 1] != ')')
            {
                throw new DataTypeException(Formatter.String(Resources.Ex_Ea_Data_DataTypeFactory_InvalidTypeFullName, typeFullName));
            }

            int commaIndex = typeFullName.IndexOf(',', openParenIndex + 1);
            if (commaIndex < 0)
            {
                typeName = typeFullName.Substring(0, openParenIndex);
                length = Int32.Parse(typeFullName.Substring(openParenIndex + 1, typeFullName.Length - openParenIndex - 2));
                precision = scale = 0;
                return TypeStyle.LengthBased;
            }

            typeName = typeFullName.Substring(0, openParenIndex);
            length = 0;
            precision = byte.Parse(typeFullName.Substring(openParenIndex + 1, commaIndex - openParenIndex - 1));
            scale = byte.Parse(typeFullName.Substring(commaIndex + 1, typeFullName.Length - commaIndex - 2));
            return TypeStyle.PrecisionBased;
        }

        /// <summary>
        /// 
        /// </summary>
        private enum TypeStyle
        {
            FixedSize,
            LengthBased,
            PrecisionBased
        }
    }
}