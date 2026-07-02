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
    public sealed class JsonValue: JsonObject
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
        public override JsonObject Clone()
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
        protected override void InnerCopyTo(JsonObject target)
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
                case BaseType.DateTime:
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
    }
}
