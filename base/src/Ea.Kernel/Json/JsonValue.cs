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
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Ea.Xml;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Serializable]
    [GuidAttribute("1fd67403-e767-4f4f-8db8-8ea3ac2ced19")] //0374d61f67e74f4f8db88ea3ac2ced19
    public sealed class JsonValue: JsonNode
    {
        private object value;
        private bool isRawJs;
        private bool forceNumeric;

        /// <summary>
        /// 
        /// </summary>
        internal JsonValue()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public JsonValue(object value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="forceNumeric">强制按数值</param>
        public JsonValue(object value, bool forceNumeric)
        {
            this.value = value;
            this.forceNumeric = forceNumeric;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsStatement"></param>
        /// <param name="isRawJs"></param>
        public JsonValue(string jsStatement, bool isRawJs)
        {
            value = jsStatement;
            this.isRawJs = isRawJs;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get { return value; }
        }

        /// <summary>
        /// 获取值并自动转换为目标类型（参照标准JSON库方式：数值互转、字符串与数值/布尔/日期/枚举互转、Guid/Comb/DataKey 文本解析、Base64 转字节数组等）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="JsonException">值无法转换为目标类型时抛出</exception>
        public override T GetValue<T>()
        {
            return ConvertTo<T>(Value);
        }

        /// <summary>
        /// 尝试获取值并自动转换为目标类型。值为 null 或无法转换时返回 false（参照标准JSON库的Try语义，不抛出异常）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool TryGetValue<T>(out T value)
        {
            if (Value == null)
            {
                // 值为 null 视为取不到值
                value = default(T);
                return false;
            }
            try
            {
                value = ConvertTo<T>(Value);
                return true;
            }
            catch (JsonException)
            {
                // 参照标准JSON库的Try语义：类型无法转换时返回false，不抛出异常
                value = default(T);
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>
        private static string ReadRawString(ref Utf8JsonReader reader)
        {
            return Encoding.UTF8.GetString(reader.ValueSpan);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal override void ReadJson(ref Utf8JsonReader reader)
        {
            switch(reader.TokenType)
            {
                case JsonTokenType.String:
                    value = reader.GetString();
                    break;

                case JsonTokenType.Comment:
                    value = reader.GetComment();
                    break;

                case JsonTokenType.Number:
                    if (reader.TryGetInt32(out int intValue))
                    {
                        // 尝试处理为整数（常用于状态码）
                        value = intValue;
                    }
                    else if (reader.TryGetInt64(out long longValue))
                    {
                        // 尝试处理为长整数（常用于Id）
                        value = longValue;
                    }
                    else
                    {
                        value = ReadRawString(ref reader);
                    }
                    break;

                case JsonTokenType.True:
                case JsonTokenType.False:
                    value = reader.GetBoolean();
                    break;

                case JsonTokenType.Null:
                    value = null;
                    break;

                default:
                    throw new NotSupportedException(String.Format("Not support token type: {0}", reader.TokenType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal override void WriteJson(Utf8JsonWriter writer)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            if (isRawJs)
            {
                writer.WriteRawValue((string) value, true);
                return;
            }

            Type valueType = value.GetType();
            BaseType baseValueType = BaseTypeUtil.GetBaseType(valueType);
            switch(baseValueType)
            {
                case BaseType.Boolean:
                    writer.WriteBooleanValue((bool) value);
                    break;

                case BaseType.Byte:
                    writer.WriteNumberValue((byte) value);
                    break;

                case BaseType.Char:
                    writer.WriteStringValue(value.ToString());
                    break;

                case BaseType.DateTime:
                    writer.WriteStringValue(Plain.Serialize((DateTime) value));
                    break;

                case BaseType.Date:
                    writer.WriteStringValue(Plain.Serialize((DateOnly) value));
                    break;

                case BaseType.Time:
                    writer.WriteStringValue(Plain.Serialize((TimeOnly) value));
                    break;

                case BaseType.DateTimeOffset:
                    writer.WriteStringValue(Plain.Serialize((DateTimeOffset) value));
                    break;

                case BaseType.Decimal:
                    if (forceNumeric) writer.WriteNumberValue((decimal) value);
                    else writer.WriteStringValue(Plain.Serialize((decimal)value));
                    break;

                case BaseType.Double:
                    if (forceNumeric) writer.WriteNumberValue((double)value);
                    else writer.WriteStringValue(Plain.Serialize((double) value));
                    break;

                case BaseType.Comb:
                    // Comb处理为文本
                    writer.WriteStringValue(Plain.Serialize((Comb) value));
                    break;

                case BaseType.Int16:
                    writer.WriteNumberValue((Int16)value);
                    break;

                case BaseType.Int32:
                    writer.WriteNumberValue((Int32) value);
                    break;

                case BaseType.Int64:
                    writer.WriteNumberValue((Int64)value);
                    break;

                case BaseType.SByte:
                    writer.WriteNumberValue((sbyte)value);
                    break;

                case BaseType.Single:
                    writer.WriteStringValue(Plain.Serialize((Single) value));
                    break;

                case BaseType.String:
                    writer.WriteStringValue((string) value);
                    break;

                case BaseType.UInt16:
                    writer.WriteNumberValue((UInt16) value);
                    break;

                case BaseType.UInt32:
                    writer.WriteNumberValue((UInt32)value);
                    break;

                case BaseType.UInt64:
                    writer.WriteNumberValue((UInt64)value);
                    break;

                case BaseType.DataKey:
                    writer.WriteStringValue(((DataKey)value).ToString());
                    break;

                default:
                    if (valueType.IsEnum)
                    {
                        writer.WriteStringValue(value.ToString());
                        break;
                    }
                    else if (valueType == typeof(byte[]))
                    {
                        writer.WriteBase64StringValue((byte[])value);
                        break;
                    }
                    else
                    {
                        throw new NotSupportedException(String.Format("{0}({1})", value, valueType));
                    }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>
        private static string ReadRawString(ref StreamUtf8JsonReader reader)
        {
            return Encoding.UTF8.GetString(reader.ValueSpan);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal override void ReadJson(ref StreamUtf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    value = reader.GetString();
                    break;

                case JsonTokenType.Comment:
                    value = reader.GetComment();
                    break;

                case JsonTokenType.Number:
                    if (reader.TryGetInt32(out int intValue))
                    {
                        // 尝试处理为整数（常用于状态码）
                        value = intValue;
                    }
                    else if (reader.TryGetInt64(out long longValue))
                    {
                        // 尝试处理为长整数（常用于Id）
                        value = longValue;
                    }
                    else
                    {
                        value = ReadRawString(ref reader);
                    }
                    break;

                case JsonTokenType.True:
                case JsonTokenType.False:
                    value = reader.GetBoolean();
                    break;

                case JsonTokenType.Null:
                    value = null;
                    break;

                default:
                    throw new NotSupportedException(String.Format("Not support token type: {0}", reader.TokenType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override JsonNode Clone()
        {
            JsonValue clone = new JsonValue();
            clone.value = value;
            clone.isRawJs = isRawJs;
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        protected override void InnerCopyTo(JsonNode target)
        {
            JsonValue targetJson = (JsonValue) target;
            targetJson.value = value;
            targetJson.isRawJs = isRawJs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Value.ToString();
        }

        /// <summary>
        /// 参照标准JSON库的方式，将JSON值自动转换为目标类型。
        /// 支持数值互转、字符串与数值/布尔/日期/枚举互转、Guid/Comb/DataKey 文本解析、Base64 转字节数组、可空类型等。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        private static T ConvertTo<T>(object value)
        {
            try
            {
                return (T)ConvertValue(value, typeof(T));
            }
            catch (JsonException)
            {
                throw;
            }
            catch (Exception ex) when (ex is InvalidCastException || ex is FormatException || ex is OverflowException || ex is ArgumentException)
            {
                throw new JsonException(string.Format("Cannot convert value \"{0}\" from {1} to {2}.", value, value?.GetType(), typeof(T)), ex);
            }
        }

        /// <summary>
        /// 参照标准JSON库的方式，将JSON值自动转换为目标类型
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <returns></returns>
        private static object ConvertValue(object value, Type targetType)
        {
            if (value == null)
            {
                // null 转换为目标类型的默认值（引用类型/可空类型为null，值类型为default）
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
            }

            Type valueType = value.GetType();

            // 可空类型：转为对基础类型转换
            Type underlyingType = Nullable.GetUnderlyingType(targetType);
            if (underlyingType != null)
            {
                return ConvertValue(value, underlyingType);
            }

            // 目标类型可以直接接收原值（object、相同类型、基类等）
            if (targetType.IsAssignableFrom(valueType))
            {
                return value;
            }

            // 字符串
            if (targetType == typeof(string))
            {
                return Convert.ToString(value, CultureInfo.InvariantCulture);
            }

            // 布尔
            if (targetType == typeof(bool))
            {
                if (value is string boolText)
                {
                    return bool.Parse(boolText);
                }
                return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
            }

            // 字符
            if (targetType == typeof(char))
            {
                if (value is string charText && charText.Length > 0)
                {
                    return charText[0];
                }
                return Convert.ToChar(value, CultureInfo.InvariantCulture);
            }

            // 日期时间
            if (targetType == typeof(DateTime))
            {
                if (value is string dateText)
                {
                    return DateTime.Parse(dateText, CultureInfo.InvariantCulture);
                }
                return Convert.ToDateTime(value, CultureInfo.InvariantCulture);
            }

            // 日期时间（含偏移）
            if (targetType == typeof(DateTimeOffset))
            {
                if (value is string dateTimeOffsetText)
                {
                    return DateTimeOffset.Parse(dateTimeOffsetText, CultureInfo.InvariantCulture);
                }
                return new DateTimeOffset(Convert.ToDateTime(value, CultureInfo.InvariantCulture), TimeSpan.Zero);
            }

            // 日期
            if (targetType == typeof(DateOnly))
            {
                if (value is string dateOnlyText)
                {
                    return DateOnly.Parse(dateOnlyText, CultureInfo.InvariantCulture);
                }
                return DateOnly.FromDateTime(Convert.ToDateTime(value, CultureInfo.InvariantCulture));
            }

            // 时间
            if (targetType == typeof(TimeOnly))
            {
                if (value is string timeOnlyText)
                {
                    return TimeOnly.Parse(timeOnlyText, CultureInfo.InvariantCulture);
                }
                return TimeOnly.FromDateTime(Convert.ToDateTime(value, CultureInfo.InvariantCulture));
            }

            // Guid（JSON 中为文本）
            if (targetType == typeof(Guid))
            {
                if (value is string guidText)
                {
                    return Guid.Parse(guidText);
                }
                throw new JsonException(string.Format("Cannot convert value \"{0}\" from {1} to {2}.", value, valueType, targetType));
            }

            // Comb（JSON 中序列化为文本）
            if (targetType == typeof(Comb))
            {
                if (value is string combText)
                {
                    return Comb.Parse(combText);
                }
                throw new JsonException(string.Format("Cannot convert value \"{0}\" from {1} to {2}.", value, valueType, targetType));
            }

            // DataKey（JSON 中序列化格式为 "EntitySn.Id"）
            if (targetType == typeof(DataKey))
            {
                if (value is string dataKeyText)
                {
                    int dotIndex = dataKeyText.IndexOf('.');
                    if (dotIndex > 0)
                    {
                        return new DataKey(int.Parse(dataKeyText[..dotIndex], CultureInfo.InvariantCulture),
                            Comb.Parse(dataKeyText[(dotIndex + 1)..]));
                    }
                }
                throw new JsonException(string.Format("Cannot convert value \"{0}\" from {1} to {2}.", value, valueType, targetType));
            }

            // 字节数组（JSON 中为 Base64 文本）
            if (targetType == typeof(byte[]))
            {
                if (value is string base64Text)
                {
                    return Convert.FromBase64String(base64Text);
                }
                throw new JsonException(string.Format("Cannot convert value \"{0}\" from {1} to {2}.", value, valueType, targetType));
            }

            // 枚举
            if (targetType.IsEnum)
            {
                if (value is string enumText)
                {
                    return Enum.Parse(targetType, enumText, true);
                }
                return Enum.ToObject(targetType, value);
            }

            // 数值类型
            if (IsNumericType(targetType))
            {
                if (value is bool boolValue)
                {
                    // 布尔按 0/1 处理
                    return Convert.ChangeType(boolValue ? 1 : 0, targetType, CultureInfo.InvariantCulture);
                }
                return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
            }

            // 其他类型：尝试通用转换
            return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 是否为数值类型（byte/sbyte/short/ushort/int/uint/long/ulong/float/double/decimal）
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static bool IsNumericType(Type type)
        {
            TypeCode typeCode = Type.GetTypeCode(type);
            return typeCode >= TypeCode.Byte && typeCode <= TypeCode.Decimal;
        }

        /// <summary>
        /// 是否支持指定的数据类型
        /// </summary>
        /// <param name="valueType"></param>
        /// <returns></returns>
        internal static bool IsSupport(Type valueType)
        {
            BaseType baseValueType = BaseTypeUtil.GetBaseType(valueType);
            switch (baseValueType)
            {
                case BaseType.Boolean:
                case BaseType.Byte:
                case BaseType.Char:
                case BaseType.Date:
                case BaseType.DateTime:
                case BaseType.Time:
                case BaseType.DateTimeOffset:
                case BaseType.Decimal:
                case BaseType.Double:
                case BaseType.Comb:
                case BaseType.Int16:
                case BaseType.Int32:
                case BaseType.Int64:
                case BaseType.SByte:
                case BaseType.Single:
                case BaseType.String:
                case BaseType.UInt16:
                case BaseType.UInt32:
                case BaseType.UInt64:
                case BaseType.DataKey:
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsStatement"></param>
        /// <returns></returns>
        public static JsonValue Raw(string jsStatement)
        {
            return new JsonValue(jsStatement, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static JsonValue Create(object value)
        {
            return new JsonValue(value);
        }
    }
}
