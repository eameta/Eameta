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

using ProtoBuf;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class BaseTypeUtil
    {
        public static readonly Type TypeBoolean = typeof (Boolean);
        public static readonly Type TypeByte = typeof (Byte);
        public static readonly Type TypeChar = typeof(Char);
        public static readonly Type TypeDate = typeof(DateOnly);
        public static readonly Type TypeDateTime = typeof(DateTime);
        public static readonly Type TypeDateTimeOffset = typeof(DateTimeOffset);
        public static readonly Type TypeDecimal = typeof(Decimal);
        public static readonly Type TypeDouble = typeof(Double);
        public static readonly Type TypeComb = typeof(Comb);
        public static readonly Type TypeInt16 = typeof(Int16);
        public static readonly Type TypeInt32 = typeof(Int32);
        public static readonly Type TypeInt64 = typeof(Int64);
        public static readonly Type TypeSByte = typeof(SByte);
        public static readonly Type TypeSingle = typeof(Single);
        public static readonly Type TypeString = typeof(String);
        public static readonly Type TypeTime = typeof(TimeOnly);
        public static readonly Type TypeUInt16 = typeof(UInt16);
        public static readonly Type TypeUInt32 = typeof(UInt32);
        public static readonly Type TypeUInt64 = typeof(UInt64);

        public static readonly Type TypeDataKey = typeof(DataKey);

        // 其它常用类型
        public static readonly Type TypeObject = typeof (object);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsBaseType(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return GetBaseType(type) != BaseType.Other;
        }

        #region GetBaseType(Type)

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static BaseType GetBaseType(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);

            if(TypeBoolean == type)
            {
                return BaseType.Boolean;
            }

            if(TypeByte == type)
            {
                return BaseType.Byte;
            }

            if (TypeChar == type)
            {
                return BaseType.Char;
            }

            if (TypeDate == type)
            {
                return BaseType.Date;
            }

            if (TypeDateTime == type)
            {
                return BaseType.DateTime;
            }

            if (TypeDateTimeOffset == type)
            {
                return BaseType.DateTimeOffset;
            }

            if (TypeTime == type)
            {
                return BaseType.Time;
            }

            if (TypeDecimal == type)
            {
                return BaseType.Decimal;
            }

            if (TypeDouble == type)
            {
                return BaseType.Double;
            }

            if (TypeComb == type)
            {
                return BaseType.Comb;
            }

            if(TypeInt16 == type)
            {
                return BaseType.Int16;
            }

            if (TypeInt32 == type)
            {
                return BaseType.Int32;
            }

            if (TypeInt64 == type)
            {
                return BaseType.Int64;
            }

            if (TypeSByte == type)
            {
                return BaseType.SByte;
            }

            if (TypeSingle == type)
            {
                return BaseType.Single;
            }

            if (TypeString == type)
            {
                return BaseType.String;
            }

            if (TypeUInt16 == type)
            {
                return BaseType.UInt16;
            }

            if (TypeUInt32 == type)
            {
                return BaseType.UInt32;
            }

            if (TypeUInt64 == type)
            {
                return BaseType.UInt64;
            }

            if (TypeDataKey == type)
            {
                return BaseType.DataKey;
            }

            return BaseType.Other;
        }

        #endregion

        #region GetType(BaseType)

        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseType"></param>
        /// <returns></returns>
        internal static Type GetType(BaseType baseType)
        {
            switch(baseType)
            {
                case BaseType.Boolean:
                    return TypeBoolean;

                case BaseType.Byte:
                    return TypeByte;

                case BaseType.Char:
                    return TypeChar;

                case BaseType.Date:
                    return TypeDate;

                case BaseType.DateTime:
                    return TypeDateTime;

                case BaseType.DateTimeOffset:
                    return TypeDateTimeOffset;

                case BaseType.Time:
                    return TypeTime;

                case BaseType.Decimal:
                    return TypeDecimal;

                case BaseType.Double:
                    return TypeDouble;

                case BaseType.Comb:
                    return TypeComb;

                case BaseType.Int16:
                    return TypeInt16;

                case BaseType.Int32:
                    return TypeInt32;

                case BaseType.Int64:
                    return TypeInt64;

                case BaseType.SByte:
                    return TypeSByte;

                case BaseType.Single:
                    return TypeSingle;

                case BaseType.String:
                    return TypeString;

                case BaseType.UInt16:
                    return TypeUInt16;

                case BaseType.UInt32:
                    return TypeUInt32;

                case BaseType.UInt64:
                    return TypeUInt64;

                case BaseType.DataKey:
                    return TypeDataKey;

                default:
                    throw new NotSupportedException(baseType.ToString());
            }
        }

        #endregion

        #region GetType(string)

        /// <summary>
        /// 获取常用类型，找不到时返回空
        /// </summary>
        /// <param name="typeName"></param>
        /// <returns></returns>
        internal static Type GetType(string typeName)
        {
            switch (typeName)
            {
                case "System.Boolean":
                    return TypeBoolean;

                case "System.Byte":
                    return TypeByte;

                case "System.Char":
                    return TypeChar;

                case "System.Date":
                    return TypeDate;

                case "System.DateTime":
                    return TypeDateTime;

                case "System.DateTimeOffset":
                    return TypeDateTimeOffset;

                case "System.Time":
                    return TypeTime;

                case "System.Decimal":
                    return TypeDecimal;

                case "System.Double":
                    return TypeDouble;

                case "Ea.Comb":
                    return TypeComb;

                case "System.Int16":
                    return TypeInt16;

                case "System.Int32":
                    return TypeInt32;

                case "System.Int64":
                    return TypeInt64;

                case "System.SByte":
                    return TypeSByte;

                case "System.Single":
                    return TypeSingle;

                case "System.String":
                    return TypeString;

                case "System.UInt16":
                    return TypeUInt16;

                case "System.UInt32":
                    return TypeUInt32;

                case "System.UInt64":
                    return TypeUInt64;

                default:
                    return null;
            }
        }

        #endregion

        #region 对象数组转二进制

        /// <summary>
        /// 对象数组转二进制
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static byte[] GetBytes(object[] values)
        {
            ArgumentValidation.CheckNull(nameof(values), values);
            MemoryStream ms = new MemoryStream();
            foreach(object value in values)
            {
                if (value == null)
                {
                    ms.WriteByte(byte.MinValue);
                    continue;
                }

                WriteBytes(ms, value);
            }
            return ms.ToArray();
        }

        #endregion

        #region 二进制转对象数组

        /// <summary>
        /// 二进制转对象数组
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static object[] GetObjects(byte[] bytes)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);

            if (bytes.Length == 0)
            {
                return CUtil.EmptyObjects;
            }

            List<object> objects = new List<object>();
            int index = 0;
            do
            {
                byte type = bytes[index];
                index++;

                if (type == byte.MinValue)
                {
                    objects.Add(null);
                    continue;
                }

                BaseType baseType = (BaseType)Enum.ToObject(typeof(BaseType), type);
                objects.Add(ReadBytes(bytes, baseType, ref index));
            } while (index < bytes.Length);

            return objects.ToArray();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        public static byte[] GetBytes<T>(Dictionary<T, object> dictionary)
        {
            ArgumentValidation.CheckNull(nameof(dictionary), dictionary);

            KeyValues<T> keyValues = new KeyValues<T>();
            keyValues.Items = CUtil.Convert(dictionary, kv => new KeyValue<T>() { Key = kv.Key, Value = kv.Value }).ToArray();
            MemoryStream ms = new MemoryStream();
            Serializer.Serialize<KeyValues<T>>(ms, keyValues);
            return ms.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] GetBytes(object value)
        {
            if (value == null)
            {
                return new byte[] { byte.MinValue };
            }

            MemoryStream ms = new MemoryStream();
            WriteBytes(ms, value);
            return ms.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static object GetObject(byte[] bytes)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);

            byte type = bytes[0];

            if (type == byte.MinValue)
            {
                return null;
            }

            BaseType baseType = (BaseType)Enum.ToObject(typeof(BaseType), type);
            int index = 1;
            return ReadBytes(bytes, baseType, ref index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static Dictionary<T, object> GetDictionary<T>(byte[] bytes)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);
            KeyValues<T> keyValues = Serializer.Deserialize<KeyValues<T>>((ReadOnlyMemory<byte>)bytes);
            Dictionary<T, object> dictionary = new Dictionary<T, object>();
            if (keyValues.Items != null && keyValues.Items.Length > 0)
            {
                foreach (KeyValue<T> keyValue in keyValues.Items)
                {
                    dictionary.Add(keyValue.Key, keyValue.Value);
                }
            }
            return dictionary;
        }

        #region 私有方法 - 写入字节

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ms"></param>
        /// <param name="value"></param>
        private static void WriteBytes(MemoryStream ms, object value)
        {
            BaseType type = GetBaseType(value.GetType());
            ms.WriteByte(Convert.ToByte((int)type));

            if (type == BaseType.String)
            {
                byte[] stringBytes = Encoding.UTF8.GetBytes((string)value);
                // 字符串长度
                ms.Write(BitConverter.GetBytes(stringBytes.Length));
                ms.Write(stringBytes);
            }
            else
            {
                switch (type)
                {
                    case BaseType.Boolean:
                        ms.Write(BitConverter.GetBytes((Boolean)value));
                        break;

                    case BaseType.Byte:
                        ms.WriteByte((Byte)value);
                        break;

                    case BaseType.Char:
                        ms.Write(BitConverter.GetBytes((Char)value));
                        break;

                    case BaseType.Comb:
                        ms.Write(((Comb)value).ToByteArray());
                        break;

                    case BaseType.Date:
                        ms.Write(BitConverter.GetBytes(((DateOnly)value).DayNumber));
                        break;

                    case BaseType.DateTime:
                        ms.Write(BitConverter.GetBytes(((DateTime)value).Ticks));
                        break;

                    case BaseType.DateTimeOffset:
                        var dto = (DateTimeOffset)value;
                        ms.Write(BitConverter.GetBytes(dto.UtcTicks));
                        ms.Write(BitConverter.GetBytes((int)dto.Offset.TotalMinutes));
                        break;

                    case BaseType.Time:
                        var time = (TimeOnly)value;
                        ms.Write(BitConverter.GetBytes(time.Hour * 3600 + time.Minute * 60 + time.Second));
                        break;

                    case BaseType.Decimal:
                        foreach (int i in decimal.GetBits((Decimal)value))
                        {
                            ms.Write(BitConverter.GetBytes(i));
                        }
                        break;

                    case BaseType.Double:
                        ms.Write(BitConverter.GetBytes((Double)value));
                        break;

                    case BaseType.Int16:
                        ms.Write(BitConverter.GetBytes((Int16)value));
                        break;

                    case BaseType.Int32:
                        ms.Write(BitConverter.GetBytes((Int32)value));
                        break;

                    case BaseType.Int64:
                        ms.Write(BitConverter.GetBytes((Int64)value));
                        break;

                    case BaseType.SByte:
                        ms.WriteByte((byte)(sbyte)value);
                        break;

                    case BaseType.Single:
                        ms.Write(BitConverter.GetBytes((Single)value));
                        break;

                    case BaseType.UInt16:
                        ms.Write(BitConverter.GetBytes((UInt16)value));
                        break;

                    case BaseType.UInt32:
                        ms.Write(BitConverter.GetBytes((UInt32)value));
                        break;

                    case BaseType.UInt64:
                        ms.Write(BitConverter.GetBytes((UInt64)value));
                        break;

                    case BaseType.DataKey:
                        ms.Write(((DataKey)value).ToByteArray());
                        break;

                    default:
                        if (value is byte[] bytes)
                        {
                            // BaseType.Other 目前仅用于 byte[]：写入 4 字节长度 + 内容，供 ReadBytes 精确还原
                            ms.Write(BitConverter.GetBytes(bytes.Length));
                            ms.Write(bytes);
                            break;
                        }
                        throw new NotSupportedException($"Unexpected type {value.GetType()}");
                }
            }
        }

        #endregion

        #region 私有方法 - 读取字节

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="baseType"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private static object ReadBytes(byte[] bytes, BaseType baseType, ref int index)
        {
            if (baseType == BaseType.String)
            {
                int length = BitConverter.ToInt32(bytes, index);
                index += 4;
                string value = Encoding.UTF8.GetString(bytes, index, length);
                index += length;
                return value;
            }
            else
            {
                object result;

                switch (baseType)
                {
                    case BaseType.Boolean:
                        result = BitConverter.ToBoolean(bytes, index);
                        index++;
                        break;

                    case BaseType.Byte:
                        result = bytes[index];
                        index++;
                        break;

                    case BaseType.Char:
                        result = BitConverter.ToChar(bytes, index);
                        index += 2;
                        break;

                    case BaseType.Comb:
                        byte[] combBytes = new byte[16];
                        Array.Copy(bytes, index, combBytes, 0, 16);
                        result = Comb.NewComb(combBytes);
                        index += 16;
                        break;

                    case BaseType.Date:
                        result = DateOnly.FromDayNumber(BitConverter.ToInt32(bytes, index));
                        index += 4;
                        break;

                    case BaseType.DateTime:
                        result = new DateTime(BitConverter.ToInt64(bytes, index));
                        index += 8;
                        break;

                    case BaseType.DateTimeOffset:
                        var utcTicks = BitConverter.ToInt64(bytes, index);
                        index += 8;
                        var offsetMinutes = BitConverter.ToInt32(bytes, index);
                        index += 4;
                        // 写入的是 UTC 刻度，需先按 UTC 还原再转换到原偏移
                        // （new DateTimeOffset(ticks, offset) 的 ticks 语义是墙上时间，不能直接用 UTC 刻度）
                        result = new DateTimeOffset(utcTicks, TimeSpan.Zero).ToOffset(TimeSpan.FromMinutes(offsetMinutes));
                        break;

                    case BaseType.Time:
                        var seconds = BitConverter.ToInt32(bytes, index);
                        result = new TimeOnly(seconds / 3600, (seconds % 3600) / 60, seconds % 60);
                        index += 4;
                        break;

                    case BaseType.Decimal:
                        int[] bits = new int[4];
                        bits[0] = BitConverter.ToInt32(bytes, index);
                        index += 4;
                        bits[1] = BitConverter.ToInt32(bytes, index);
                        index += 4;
                        bits[2] = BitConverter.ToInt32(bytes, index);
                        index += 4;
                        bits[3] = BitConverter.ToInt32(bytes, index);
                        index += 4;
                        result = new decimal(bits);
                        break;

                    case BaseType.Double:
                        result = BitConverter.ToDouble(bytes, index);
                        index += 8;
                        break;

                    case BaseType.Int16:
                        result = BitConverter.ToInt16(bytes, index);
                        index += 2;
                        break;

                    case BaseType.Int32:
                        result = BitConverter.ToInt32(bytes, index);
                        index += 4;
                        break;

                    case BaseType.Int64:
                        result = BitConverter.ToInt64(bytes, index);
                        index += 8;
                        break;

                    case BaseType.SByte:
                        result = Convert.ToSByte(bytes[index]);
                        index += 1;
                        break;

                    case BaseType.Single:
                        result = BitConverter.ToSingle(bytes, index);
                        index += 4;
                        break;

                    case BaseType.UInt16:
                        result = BitConverter.ToUInt16(bytes, index);
                        index += 2;
                        break;

                    case BaseType.UInt32:
                        result = BitConverter.ToUInt32(bytes, index);
                        index += 4;
                        break;

                    case BaseType.UInt64:
                        result = BitConverter.ToUInt64(bytes, index);
                        index += 8;
                        break;

                    case BaseType.DataKey:
                        result = DataKey.FromByteArray(bytes, index);
                        index += 20;
                        break;

                    case BaseType.Other:
                        // 与 WriteBytes 的 default 分支对应：byte[] 带 4 字节长度前缀
                        int byteLength = BitConverter.ToInt32(bytes, index);
                        index += 4;
                        byte[] byteBuffer = new byte[byteLength];
                        Array.Copy(bytes, index, byteBuffer, 0, byteLength);
                        index += byteLength;
                        result = byteBuffer;
                        break;

                    default:
                        throw new NotSupportedException($"Unexpected type {baseType}");
                }
                return result;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        [ProtoContract]
        internal sealed class KeyValues<T>
        {
            [ProtoMember(1)]
            public KeyValue<T>[] Items;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        [ProtoContract]
        internal sealed class KeyValue<T>
        {
            [ProtoMember(1)]
            public T Key;

            public object Value;

            [ProtoMember(2)]
            private byte[] ValueBytes
            {
                get { return Value == null? null: GetBytes(Value); }
                set { Value = GetObject(value); }
            }
        }

        #region 范类型比较

        /// <summary>
        /// 范类型比较（非数值类型简单换型，数值类型则处理精度问题）
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public static int Compare(object a, object b)
        {
            if (a == null)
            {
                if (b == null)
                {
                    return 0;
                }
                else
                {
                    return System.Collections.Comparer.Default.Compare(a, b);
                }
            }
            else
            {
                if (b == null)
                {
                    return System.Collections.Comparer.Default.Compare(a, b);
                }
                else
                {
                    Type aType = a.GetType(),
                        bType = b.GetType();
                    if (aType == bType)
                    {
                        return System.Collections.Comparer.Default.Compare(a, b);
                    }
                    else
                    {
                        BaseType abType = GetBaseType(aType), bbType = GetBaseType(bType);
                        return ChangeTypeAndCompare(aType, abType, a, bType, bbType, b);
                    }
                }
            }
        }

        /// <summary>
        /// 转换类型并比较（主要避免精度损失）
        /// </summary>
        /// <param name="aType"></param>
        /// <param name="abType"></param>
        /// <param name="a"></param>
        /// <param name="bType"></param>
        /// <param name="bbType"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        private static int ChangeTypeAndCompare(Type aType, BaseType abType, object a, Type bType, BaseType bbType, object b)
        {
            if (abType < BaseType.SByte || abType == BaseType.Other || bbType < BaseType.SByte || bbType == BaseType.Other)
            {
                // 非数值类型，直接换型比较即可
                return System.Collections.Comparer.Default.Compare(a, Convert.ChangeType(b, aType));
            }

            // a为无符号数
            if (abType < BaseType.Byte)
            {
                // b也为无符号数
                if (bbType < BaseType.Byte)
                {
                    // 以精度高者为准
                    if (abType < bbType)
                    {
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, bType), b);
                    }
                    else
                    {
                        return System.Collections.Comparer.Default.Compare(a, Convert.ChangeType(b, aType));
                    }
                }
                else
                {
                    // b为有符号数
                    return CompareUnsignedASignedB(aType, abType, a, bType, bbType, b);
                }
            }
            else
            {
                // a为有符号数

                if (bbType < BaseType.Byte)
                {
                    // b为无符号数
                    // 颠倒比较
                    return -CompareUnsignedASignedB(bType, bbType, b, aType, abType, a);
                }
                else
                {
                    // b也为有符号数
                    if (abType < bbType)
                    {
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, bType), b);
                    }
                    else
                    {
                        return System.Collections.Comparer.Default.Compare(a, Convert.ChangeType(b, aType));
                    }
                }
            }
        }

        /// <summary>
        /// 比较无符号的A和有符号的B
        /// </summary>
        /// <param name="aType"></param>
        /// <param name="abType"></param>
        /// <param name="a"></param>
        /// <param name="bType"></param>
        /// <param name="bbType"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        private static int CompareUnsignedASignedB(Type aType, BaseType abType, object a, Type bType, BaseType bbType, object b)
        {
            switch (abType)
            {
                case BaseType.SByte:
                    if (bbType > BaseType.Byte)
                    {
                        // b的精度比a大
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, bType), b);
                    }
                    else
                    {
                        // ab精度范围互不包含，都转为更大的精度后再比较
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, typeof(short)), Convert.ChangeType(b, typeof(short)));
                    }

                case BaseType.UInt16:
                    if (bbType > BaseType.Int16)
                    {
                        // b的精度比a大
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, bType), b);
                    }
                    else
                    {
                        // ab精度范围互不包含，都转为更大的精度后再比较
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, typeof(int)), Convert.ChangeType(b, typeof(int)));
                    }

                case BaseType.UInt32:
                    if (bbType > BaseType.Int32)
                    {
                        // b的精度比a大
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, bType), b);
                    }
                    else
                    {
                        // ab精度范围互不包含，都转为更大的精度后再比较
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, typeof(long)), Convert.ChangeType(b, typeof(long)));
                    }

                case BaseType.UInt64:
                    if (bbType > BaseType.Int64)
                    {
                        // b的精度比a大
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, bType), b);
                    }
                    else
                    {
                        // ab精度范围互不包含，都转为更大的精度后再比较
                        return System.Collections.Comparer.Default.Compare(Convert.ChangeType(a, typeof(decimal)), Convert.ChangeType(b, typeof(decimal)));
                    }

                default:
                    throw new NotImplementedException($"Fail to compare {aType} with {bType}.");
            }

        }


        #endregion
    }
}
