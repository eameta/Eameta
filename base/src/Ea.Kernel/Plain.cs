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
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Ea.Data;
using Ea.Extensive;
using Ea.PlainSerialization;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 简单序列化器
    /// </summary>
    public sealed class Plain
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string TRUE = "1";
        /// <summary>
        /// 
        /// </summary>
        internal const string TRUE_LITERAL = "true";
        /// <summary>
        /// 
        /// </summary>
        internal const string FALSE = "0";
        /// <summary>
        /// 
        /// </summary>
        internal const string FALSE_LITERAL = "false";

        private static readonly Regex RegexComb32 = new Regex("^[0-9a-fA-F]{32}$", RegexOptions.Compiled);
        private static readonly Type NullableDefinitionType = typeof(Nullable<>);

        private readonly Kernel kernel;
        private readonly Dictionary<Type, IPlainSerializer> serializers = new Dictionary<Type, IPlainSerializer>();

        /// <summary>
        /// 纯文本序列化器
        /// </summary>
        /// <param name="kernel"></param>
        internal Plain(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif

            this.kernel = kernel;
            foreach (IPlainSerializer serializer in kernel.Extension.Get(ExtensionExpression.ConcreteClass(typeof (IPlainSerializer))).CreateInstances<IPlainSerializer>(kernel))
            {
                serializers.Add(serializer.Type, serializer);
            }
        }

        /// <summary>
        /// 是否可序列化，包括成员为可序列化的数组类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal bool IsSerializableInternal(Type type)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif
            Type current = type.IsArray ? type.GetElementType() : type;
            do
            {
                if (serializers.ContainsKey(current))
                {
                    return true;
                }
                current = current.BaseType;
            } while (current != null);

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool IsSerializable(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return IsSerializableInternal(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private IPlainSerializer GetSerializer(Type type)
        {
            Type current = type;
            do
            {
                IPlainSerializer serializer;
                if (serializers.TryGetValue(current, out serializer))
                {
                    return serializer;
                }

                current = current.BaseType;
            } while (current != null);

            // TODO: 这里可以考虑优化，直接把下级类型全部查找出来，提高查找速度

            throw new PlainSerializationException(Formatter.String(Resources.Ex_Ea_Plain_NotFoundSerializer, type));
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Serialize(object value)
        {
            if (value == null)
            {
                return null;
            }

            Type valueType = value.GetType();

            // 处理数组
            if (valueType.IsArray)
            {
                Array array = (Array)value;
                if (array.Length == 0)
                {
                    // 特殊处理空数组
                    return null;
                }

                Type itemType = valueType.GetElementType();
                string[] strings = new string[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    strings[i] = Serialize(array.GetValue(i));
                }
                return CsvUtil.Join(strings);
            }

            return valueType.IsEnum ? value.ToString() : GetSerializer(valueType).Serialize(kernel, value);
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="text"></param>
        /// <returns></returns>
        public T Deserialize<T>(string text)
        {
            ArgumentValidation.CheckNull(nameof(text), text);
            return (T) DeserializeInternal(typeof (T), text);
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="type"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public object Deserialize(Type type, string text)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(text), text);
            return DeserializeInternal(type, text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        internal object DeserializeInternal(Type type, string text)
        {
            // 处理数组
            if (type.IsArray)
            {
                Type itemType = type.GetElementType();
#if DEBUG
                Debug.AssertIsNotNull(itemType);
#endif
                string[] strings = CsvUtil.Split(text);
                if (itemType == BaseTypeUtil.TypeString)
                {
                    return strings;
                }

                ArrayList arrayList = new ArrayList(strings.Length);
                foreach (string itemString in strings)
                {
                    arrayList.Add(DeserializeInternal(itemType, itemString));
                }
                return arrayList.ToArray(itemType);
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == NullableDefinitionType)
            {
                if (String.IsNullOrEmpty(text))
                {
                    // 特殊处理可空值类型的空引用及空字符串
                    return null;
                }

                type = type.GetGenericArguments()[0];
            }

            return type.IsEnum ? Enum.Parse(type, text) : GetSerializer(type).Deserialize(kernel, text);
        }

        #region 常用类型的序列化及反序列化

        #region 常用类型的序列化

        /// <summary>
        /// 序列化Type，仅用于无Kernel的情况
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string Serialize(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);

            Comb typeId;
            if (Util.TryGetTypeFixedId(type, out typeId))
            {
                return String.Concat(type.FullName, ", ", type.Module.Assembly.GetName().Name, ", ", typeId);
            }
            else
            {
                return String.Concat(type.FullName, ", ", type.Module.Assembly.GetName().Name);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(Comb value)
        {
            return Formatter.Binary(BinaryFormatType.Hex, value.ToByteArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(DataKey value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(bool value)
        {
            return value ? TRUE_LITERAL : FALSE_LITERAL;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(DateOnly value)
        {
            return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        #region 日期时间

        /// <summary>
        /// 日期时间
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(DateTime value)
        {
            // 日期部分
            string datePart = value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // 时间为 00:00:00 且无微秒时，仅返回日期
            if (value.TimeOfDay == TimeSpan.Zero)
            {
                return datePart;
            }

            // 时间部分，从小时开始；时间非零时至少输出到分钟
            // 注意：不能只输出小时，否则形如 "yyyy-MM-dd HH" 的文本无法被 DateTime.Parse 解析
            string timePart = value.Hour.ToString("D2", CultureInfo.InvariantCulture) + ":" + value.Minute.ToString("D2", CultureInfo.InvariantCulture);

            // 获取微秒（截断到微秒，1 微秒 = 10 ticks）
            long subSecondTicks = value.Ticks % TimeSpan.TicksPerSecond;
            long microseconds = subSecondTicks / 10;

            // 判断是否需要输出秒
            bool hasMicrosecond = microseconds != 0;
            bool hasSecond = value.Second != 0 || hasMicrosecond;

            if (hasSecond)
            {
                timePart += ":" + value.Second.ToString("D2", CultureInfo.InvariantCulture);
            }

            if (hasMicrosecond)
            {
                string microsecondStr = microseconds.ToString("D6", CultureInfo.InvariantCulture).TrimEnd('0');
                timePart += "." + microsecondStr;
            }

            return datePart + " " + timePart;
        }

        #endregion

        #region 日期时间偏移

        /// <summary>
        /// 日期时间偏移
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(DateTimeOffset value)
        {
            // 保留原始时区偏移（不再转换为 UTC，否则偏移信息会丢失）
            string datePart = value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string offsetPart = GetOffsetSuffix(value);

            if (value.TimeOfDay == TimeSpan.Zero)
            {
                return datePart + offsetPart;
            }

            // 时间部分，从小时开始；时间非零时至少输出到分钟
            // 注意：不能只输出小时，否则形如 "yyyy-MM-dd HH+08:00" 的文本无法被 DateTimeOffset.Parse 解析
            string timePart = value.Hour.ToString("D2", CultureInfo.InvariantCulture) + ":" + value.Minute.ToString("D2", CultureInfo.InvariantCulture);

            long subSecondTicks = value.Ticks % TimeSpan.TicksPerSecond;
            long microseconds = subSecondTicks / 10; // 截断到微秒

            bool hasSecond = value.Second != 0 || microseconds != 0;

            if (hasSecond)
            {
                timePart += ":" + value.Second.ToString("D2", CultureInfo.InvariantCulture);
            }

            if (microseconds != 0)
            {
                string microsecondStr = microseconds.ToString("D6", CultureInfo.InvariantCulture).TrimEnd('0');
                timePart += "." + microsecondStr;
            }

            return datePart + " " + timePart + offsetPart;
        }

        /// <summary>
        /// 获取时区偏移后缀（零偏移输出“Z”，其它输出“+HH:mm”/“-HH:mm”）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string GetOffsetSuffix(DateTimeOffset value)
        {
            return value.Offset == TimeSpan.Zero ? "Z" : value.ToString("zzz", CultureInfo.InvariantCulture);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(TimeOnly value)
        {
            return value.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(decimal value)
        {
            string text = value.ToString();
            // 去掉小数点后无用的末尾0,如果小数点后全是0，则小数点也去掉
            int pointIndex;
            if ((pointIndex = text.LastIndexOf(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator)) > 0)
            {
                for (int i = text.Length - 1; i > pointIndex; i--)
                {
                    if (text[i] != '0')
                    {
                        return text[..(i + 1)];
                    }
                }
                return text[..pointIndex];
            }
            return text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(Single value)
        {
            if (Math.Abs(value) <= float.Epsilon)
            {
                return "0";
            }
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(double value)
        {
            if (Math.Abs(value) <= double.Epsilon)
            {
                return "0";
            }
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static string Serialize(int[] array)
        {
            ArgumentValidation.CheckNull(nameof(array), array);

            if (array.Length < 3)
            {
                switch (array.Length)
                {
                    case 0:
                        return String.Empty;

                    case 1:
                        return array[0].ToString(CultureInfo.InvariantCulture);

                    default:
                        return string.Concat(array[0], ",", array[1]);
                }
            }

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < array.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(",");
                }
                builder.Append(array[i]);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="array"></param>
        /// <returns></returns>
        public static string Serialize(string[] array)
        {
            ArgumentValidation.CheckNull(nameof(array), array);
            return CsvUtil.Join(array);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Serialize(long value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string SerializeEnum(object value)
        {
            return value.ToString();
        }

        #endregion

        #region 常用类型的反序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string[] DeserializeStringArray(string text)
        {
            return CsvUtil.Split(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="text"></param>
        /// <returns></returns>
        public static T DeserializeEnum<T>(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return (T) Enum.Parse(typeof (T), text, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static bool DeserializeBoolean(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeBoolean(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static bool InternalDeserializeBoolean(string text)
        {
            if (FALSE.Equals(text) || FALSE_LITERAL.Equals(text, StringComparison.InvariantCultureIgnoreCase))
            {
                return false;
            }
            if (TRUE.Equals(text) || TRUE_LITERAL.Equals(text, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }

            throw new EaException(String.Format("无法将“{0}”转换为布尔值。", text));
        }

        /// <summary>
        /// 尝试反序列化Guid值
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryDeserialize(string text, out Comb value)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);

            if (text.Length == 32 && RegexComb32.IsMatch(text))
            {
                value = Comb.Parse(text);
                return true;
            }

            value = Comb.Empty;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Comb DeserializeComb(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeComb(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static Comb InternalDeserializeComb(string text)
        {
            return Comb.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Int32 DeserializeInt32(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return Int32.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static Int32 InternalDeserializeInt32(string text)
        {
            return Int32.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Int32[] DeserializeInt32Array(string text)
        {
            if (String.IsNullOrEmpty(text))
            {
                return new int[0];
            }

            string[] items = CsvUtil.Split(text);
            int[] results = new int[items.Length];
            for(int i = 0; i < items.Length; i++)
            {
                results[i] = InternalDeserializeInt32(items[i]);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Int64 DeserializeInt64(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return Int64.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static Int64 InternalDeserializeInt64(string text)
        {
            return Int64.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Int64[] DeserializeInt64Array(string text)
        {
            if (String.IsNullOrEmpty(text))
            {
                return new long[0];
            }

            string[] items = CsvUtil.Split(text);
            long[] results = new long[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                results[i] = InternalDeserializeInt64(items[i]);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static DateTime DeserializeDateTime(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeDateTime(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static DateTimeOffset DeserializeDateTimeOffset(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeDateTimeOffset(text);
        }

        /// <summary>
        /// 解析日期时间文本（优先按固定区域格式，其次当前区域，并兼容历史“yyyy-MM-dd HH”格式）
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static DateTime InternalDeserializeDateTime(string text)
        {
            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime value)
                || DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value)
                || DateTime.TryParseExact(text, "yyyy-MM-dd HH", CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
            {
                return value;
            }

            return DateTime.Parse(text, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 解析日期时间偏移文本（优先按固定区域格式，其次当前区域，并兼容历史仅到小时的“yyyy-MM-dd HHZ”格式）
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static DateTimeOffset InternalDeserializeDateTimeOffset(string text)
        {
            if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset value)
                || DateTimeOffset.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out value))
            {
                return value;
            }

            if (text != null
                && text.EndsWith("Z", StringComparison.Ordinal)
                && text.Length > 1
                && DateTimeOffset.TryParse(text.Substring(0, text.Length - 1) + ":00Z", CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
            {
                return value;
            }

            try
            {
                return DateTimeOffset.Parse(text, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                // 无偏移文本按本机时区解释后可能超出 UTC 范围（如 0001-01-01 在正偏移时区），
                // 这类边界值按墙钟时间、零偏移处理（与 DateTimeUtil.ToDateTimeOffset 保持一致）
                return DateTimeUtil.ToDateTimeOffset(InternalDeserializeDateTime(text));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static DataKey DeserializeDataKey(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeDataKey(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static DataKey InternalDeserializeDataKey(string text)
        {
            int index = text.IndexOf('.');
            if (index < 0)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_DataKey_InvalidFormat, text));
            }
            return new DataKey(InternalDeserializeInt32(text.Substring(0, index)), InternalDeserializeComb(text.Substring(index + 1)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static MetaModelKey DeserializeMetaModelKey(string text)
        {
            ArgumentValidation.CheckNull(nameof(text), text);
            return MetaModelKey.Deserialize(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Decimal DeserializeDecimal(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeDecimal(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static Decimal InternalDeserializeDecimal(string text)
        {
            return Decimal.Parse(text, NumberStyles.Any);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Double DeserializeDouble(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeDouble(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static Double InternalDeserializeDouble(string text)
        {
            return Double.Parse(text, NumberStyles.Any);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Single DeserializeSingle(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeSingle(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static Single InternalDeserializeSingle(string text)
        {
            return Single.Parse(text, NumberStyles.Any);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static short DeserializeInt16(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeInt16(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static short InternalDeserializeInt16(string text)
        {
            return short.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static ushort DeserializeUInt16(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeUInt16(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static ushort InternalDeserializeUInt16(string text)
        {
            return ushort.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static uint DeserializeUInt32(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeUInt32(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static uint InternalDeserializeUInt32(string text)
        {
            return uint.Parse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static ulong DeserializeUInt64(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            return InternalDeserializeUInt64(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static ulong InternalDeserializeUInt64(string text)
        {
            return ulong.Parse(text);
        }

        #endregion

        #endregion
    }
}