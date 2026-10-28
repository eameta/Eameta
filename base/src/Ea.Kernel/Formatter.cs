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

using Ea.Data;
using Ea.Properties;
using Ea.Text;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class Formatter
    {
        /// <summary>
        /// 
        /// </summary>
        public const string LEFT_BRACKET = "(";

        /// <summary>
        /// 
        /// </summary>
        public const char LEFT_BRACKET_CHAR = '(';

        /// <summary>
        /// 
        /// </summary>
        public const string RIGHT_BRACKET = ")";

        /// <summary>
        /// 
        /// </summary>
        public const char RIGHT_BRACKET_CHAR = ')';

        /// <summary>
        /// 
        /// </summary>
        public const string DOT = ".";

        /// <summary>
        /// 
        /// </summary>
        public const char DOT_CHAR = '.';

        /// <summary>
        /// 
        /// </summary>
        public const string COMMA = ",";

        /// <summary>
        /// 
        /// </summary>
        public const char COMMA_CHAR = ',';

        /// <summary>
        /// 
        /// </summary>
        public const string COMMA_SPACE = ", ";

        /// <summary>
        /// 开括号
        /// </summary>
        public const string PAREN_OPEN = "(";

        /// <summary>
        /// 闭括号
        /// </summary>
        public const string PAREN_CLOSE = ")";

        /// <summary>
        /// 
        /// </summary>
        public const string SPACE = " ";

        /// <summary>
        /// 
        /// </summary>
        public const char SPACE_CHAR = ' ';

        /// <summary>
        /// 回车符
        /// </summary>
        public const char CR_CHAR = '\r';

        /// <summary>
        /// 换行符
        /// </summary>
        public const char LF_CHAR = '\n';

        /// <summary>
        /// .英文句号
        /// </summary>
        public const char PERIOD_CHAR = '.';

        /// <summary>
        /// ?问号
        /// </summary>
        public const char QUESTION_MARK_CHAR = '?';

        /// <summary>
        /// &amp;和符号
        /// </summary>
        public const char AMPERSAND_CHAR = '&';

        /// <summary>
        /// =等于符号
        /// </summary>
        public const char EQUAL_CHAR = '=';

        /// <summary>
        /// ！感叹号
        /// </summary>
        public const char EXCALMATORY_MARK_CHAR = '!';

        #region 字符串格式化

        /// <summary>
        /// 字符串格式化
        /// </summary>
        /// <param name="format"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string String(string format, params object[] args)
        {
            try
            {
                return string.Format(format, args);
            }
            catch (FormatException ex)
            {
                throw new FormatException(string.Format(Resources.Ex_Ea_Format_String__FormatError, format, args.Length), ex);
            }
        }

        /// <summary>
        /// 字符串格式化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="template"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string String(Kernel kernel, UsualTextTemplate template, params object[] args)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            if (args == null)
            {
                return kernel.Resource.GetString(template);
            }

            string format = kernel.Resource.GetString(template);

            object[] argStrings = new string[args.Length];
            for (int i = 0; i < args.Length; i++)
            {
                object arg = args[i];
                if (arg == null || arg is string)
                {
                    argStrings[i] = arg;
                }
                else
                {
                    if (arg is Type type)
                    {
                        argStrings[i] = kernel.Resource.GetString(type);
                    }
                    else if (kernel.Plain.IsSerializable(arg.GetType()))
                    {
                        argStrings[i] = kernel.Plain.Serialize(arg);
                    }
                    else
                    {
                        argStrings[i] = kernel.Resource.GetString(arg);
                    }
                }
            }

            if (string.IsNullOrEmpty(format))
            {
                // 无法获取格式化字符串，降级处理
                return string.Join(" ", argStrings);
            }
            return String(format, argStrings);
        }

        /// <summary>
        /// 重复叠加字符串
        /// </summary>
        /// <param name="template"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static string Repeat(string template, int count)
        {
            if (string.IsNullOrEmpty(template) || count == 1)
            {
                return template;
            }
            if (count <= 0)
            {
                return null;
            }

            int templateLength = template.Length;
            char[] templateChars = template.ToCharArray();
            char[] result = new char[templateLength * count];
            for (int i = 0; i < count; i++)
            {
                Array.Copy(templateChars, 0, result, i * templateLength, templateLength);
            }
            return new string(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="template"></param>
        /// <param name="count"></param>
        /// <param name="divider"></param>
        /// <returns></returns>
        public static string Repeat(string template, int count, string divider)
        {
            if (string.IsNullOrEmpty(divider))
            {
                return Repeat(template, count);
            }

            if (string.IsNullOrEmpty(template) || count == 1)
            {
                return template;
            }
            if (count <= 0)
            {
                return null;
            }

            int templateLength = template.Length;
            char[] templateChars = template.ToCharArray();
            int dividerLength = divider.Length;
            char[] dividerChars = divider.ToCharArray();
            char[] result = new char[templateLength*count + dividerLength*(count - 1)];
            for (int i = 0; i < count; i++)
            {
                int start = i*(templateLength + dividerLength);
                if(i > 0)
                {
                    Array.Copy(dividerChars, 0, result, start - dividerLength, dividerLength);
                }
                Array.Copy(templateChars, 0, result, start, templateLength);
            }
            return new string(result);
        }

        #endregion

        #region 截短字符串

        /// <summary>
        /// 截短字符串
        /// </summary>
        /// <param name="text"></param>
        /// <param name="maxLength"></param>
        /// <returns></returns>
        public static string Ellipsis(string text, int maxLength)
        {
            ArgumentValidation.CheckRange(nameof(maxLength), maxLength, 1, Int32.MaxValue);

            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            if (maxLength < text.Length)
            {
                return text.Substring(0, maxLength) + "...";
            }
            return text;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string EscapeDoubleQuotationMark(string text)
        {
            return string.IsNullOrEmpty(text) ? text : text.Replace(@"\", @"\\").Replace(@"""", @"\""");
        }

        #region 分析格式化字符串

        /// <summary>
        /// 分析格式化字符串
        /// </summary>
        /// <param name="formatString"></param>
        /// <returns></returns>
        public static FormatStringSegment[] ParseFormatString(string formatString)
        {
            if (formatString == null)
            {
                return new FormatStringSegment[0];
            }
            if (formatString.Length == 0)
            {
                return new FormatStringSegment[] {new FormatStringTextSegment(string.Empty)};
            }

            List<FormatStringSegment> segments = new List<FormatStringSegment>();

            char previous = '\0';
            FormatStringParseStatus status = FormatStringParseStatus.Text;
            List<char> buffer = new List<char>();
            for (int i = 0; i < formatString.Length; i++)
            {
                char current = formatString[i];
                switch (current)
                {
                    case '{':
                        if (previous == '{')
                        {
                            // 连续两个{{处理一个{
                            buffer.Add(current);
                            previous = '\0';
                            status = FormatStringParseStatus.Text;
                        }
                        else
                        {
                            if (status == FormatStringParseStatus.Text)
                            {
                                // 可能进入参数片段（也有可能是连续两个{{）
                                status = FormatStringParseStatus.Token;
                                previous = current;
                            }
                            else
                            {
                                // 参数内不允许有括号{
                                throw new FormatStringException(String(Resources.Ex_Ea_Formatter_ParseFormatString_Error, formatString, i, current));
                            }
                        }
                        break;

                    case '}':
                        if (status == FormatStringParseStatus.Token)
                        {
                            // 结束参数
                            if (buffer.Count == 0)
                            {
                                // 空参数，格式异常
                                throw new FormatStringException(String(Resources.Ex_Ea_Formatter_ParseFormatString_Error, formatString, i, current));
                            }
                            segments.Add(new FormatStringTokenSegment(Plain.DeserializeInt32(new string(buffer.ToArray()))));
                            buffer.Clear();
                            status = FormatStringParseStatus.Text;
                            previous = '\0';
                        }
                        else
                        {
                            // 遇到普通反括号
                            buffer.Add(current);
                            previous = current;
                        }
                        break;

                    default:
                        if (status == FormatStringParseStatus.Token)
                        {
                            if (previous == '{')
                            {
                                // 正式进入参数片段，处理之前的文本片段
                                if (buffer.Count > 0)
                                {
                                    segments.Add(new FormatStringTextSegment(new string(buffer.ToArray())));
                                    buffer.Clear();
                                }
                            }
                        }
                        buffer.Add(current);
                        previous = current;
                        break;
                }
            }

            if (buffer.Count > 0)
            {
                if (status == FormatStringParseStatus.Text)
                {
                    // 分析最后一个片段中的扩展名信息
                    string lastSegmentString = new string(buffer.ToArray());
                    segments.Add(new FormatStringTextSegment(lastSegmentString));
                }
                else
                {
                    // 语法错误，没有封闭的参数
                    throw new FormatStringException(String(Resources.Ex_Ea_Formatter_ParseFormatString_Error, formatString, formatString.Length - 1, formatString[formatString.Length - 1]));
                }
            }

            return segments.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        private enum FormatStringParseStatus
        {
            Text,
            Token
        }

        #endregion

        #region 文件大小

        /// <summary>
        /// 格式化内存大小（文件大小）
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public static string MemorySize(long size)
        {
            if (size < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size));
            }

            if (size >= 1073741824)
            {
                return string.Format("{0:########0.00}GB", ((Double) size)/1073741824);
            }

            if (size >= 1048576)
            {
                return string.Format("{0:####0.00}MB", ((Double) size)/1048576);
            }

            if (size >= 1024)
            {
                return string.Format("{0:####0.00}KB", ((Double) size)/1024);
            }

            return string.Format("{0}B", size);
        }

        /// <summary>
        /// 格式化内存大小（文件大小）
        /// </summary>
        /// <param name="size"></param>
        /// <param name="scale"></param>
        /// <returns></returns>
        public static string MemorySize(long size, int scale)
        {
            if (size < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size));
            }

            string scaleSegment = scale <= 0 ? string.Empty : $".{new string('0', scale)}";

            if (size >= 1073741824)
            {
                return string.Format($"{{0:########0{scaleSegment}}}GB", ((Double)size) / 1073741824);
            }

            if (size >= 1048576)
            {
                return string.Format($"{{0:####0{scaleSegment}}}MB", ((Double)size) / 1048576);
            }

            if (size >= 1024)
            {
                return string.Format($"{{0:####0{scaleSegment}}}KB", ((Double)size) / 1024);
            }

            return string.Format("{0}B", size);
        }

        /// <summary>
        /// 格式化内存大小（文件大小）
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public static string MemorySizeCompact(long size)
        {
            if (size < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size));
            }

            if (size >= 1073741824)
            {
                return string.Format("{0:########0}GB", ((Double)size) / 1073741824);
            }

            if (size >= 1048576)
            {
                return string.Format("{0:####0}MB", ((Double)size) / 1048576);
            }

            if (size >= 1024)
            {
                return string.Format("{0:####0}KB", ((Double)size) / 1024);
            }

            return string.Format("{0:####0.00}KB", ((Double)size) / 1024);
        }

        #endregion

        #region 二进制格式化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formatType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Binary(BinaryFormatType formatType, byte[] value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return BinaryFormatter.Format(formatType, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formatType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        internal static string InternalBinary(BinaryFormatType formatType, byte[] value)
        {
            Debug.Assert(value != null);
            return BinaryFormatter.Format(formatType, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formatType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] ToBinary(BinaryFormatType formatType, string value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return BinaryFormatter.Unformat(formatType, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formatType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        internal static byte[] InternalToBinary(BinaryFormatType formatType, string value)
        {
            Debug.Assert(value != null);
            return BinaryFormatter.Unformat(formatType, value);
        }

        #region 内嵌类 - 二进制格式化工具类

        /// <summary>
        /// 内嵌类 - 二进制格式化工具类
        /// </summary>
        private static class BinaryFormatter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="formatType"></param>
            /// <param name="value"></param>
            /// <returns></returns>
            public static string Format(BinaryFormatType formatType, byte[] value)
            {
                switch (formatType)
                {
                    case BinaryFormatType.Base64:
                        return Convert.ToBase64String(value);

                    case BinaryFormatType.Base64UrlSafe:
                        return Base64UrlSafe.GetString(value);

                    case BinaryFormatType.Hex:
                        return FormatHex("x2", value);

                    case BinaryFormatType.HexUpper:
                        return FormatHex("X2", value);

                    case BinaryFormatType.ZBase32:
                        return new ZBase32Encoder().Encode(value);

                    case BinaryFormatType.Base32:
                        return new Base32Encoder().Encode(value);

                    case BinaryFormatType.Base32Zero:
                        return new Base32Encoder('0').Encode(value);

                    default:
                        throw new NotSupportedException();
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="format"></param>
            /// <param name="value"></param>
            /// <returns></returns>
            private static string FormatHex(string format, byte[] value)
            {
                StringBuilder builder = new StringBuilder(value.Length * 2);
                for (int i = 0; i < value.Length; i++)
                {
                    builder.Append(value[i].ToString(format, CultureInfo.InvariantCulture));
                }
                return builder.ToString();
            }

            /// <summary>
            /// 反格式化，将格式化文本转换为字节数组
            /// </summary>
            /// <param name="formatType"></param>
            /// <param name="value"></param>
            /// <returns></returns>
            public static byte[] Unformat(BinaryFormatType formatType, string value)
            {
                switch (formatType)
                {
                    case BinaryFormatType.Base64:
                        return Convert.FromBase64String(value);

                    case BinaryFormatType.Base64UrlSafe:
                        return Base64UrlSafe.GetBytes(value);

                    case BinaryFormatType.Hex:
                    case BinaryFormatType.HexUpper:
                        return HexToBytes(value);

                    case BinaryFormatType.ZBase32:
                        return new ZBase32Encoder().Decode(value);

                    case BinaryFormatType.Base32:
                        return new Base32Encoder().Decode(value);

                    case BinaryFormatType.Base32Zero:
                        return new Base32Encoder('0').Decode(value);

                    default:
                        throw new NotSupportedException();
                }
            }

        }

        #endregion

        #endregion

        /// <summary>
        /// 转换16进制字符串为二进制数组
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        public static byte[] HexToBytes(string hex)
        {
            if(hex is null)
            {
                return null;
            }

            if (hex.Length == 0)
            {
                return Array.Empty<byte>();
            }

            if ((hex.Length & 1) != 0)
            {
                throw new ArgumentException(string.Format(Resources.Ex_Ea_Formatter_HexToBytes_ArgumentError, hex));
            }

            int byteCount = hex.Length / 2;
            byte[] results = new byte[byteCount];

            ReadOnlySpan<char> chars = hex.AsSpan();

            for (int i = 0; i < byteCount; i++)
            {
                char high = chars[i * 2];
                char low = chars[i * 2 + 1];

                // 手动解析十六进制字符（避免 Parse 开销）
                static byte CharToHex(char c)
                {
                    return c switch
                    {
                        >= '0' and <= '9' => (byte)(c - '0'),
                        >= 'a' and <= 'f' => (byte)(c - 'a' + 10),
                        >= 'A' and <= 'F' => (byte)(c - 'A' + 10),
                        _ => ThrowInvalidHexChar(c)
                    };
                }

                results[i] = (byte)((CharToHex(high) << 4) | CharToHex(low));
            }

            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        [DoesNotReturn]
        static byte ThrowInvalidHexChar(char c) => throw new ArgumentException($"Invalid hex character: '{c}'.");

        /// <summary>
        /// 转换连字符名称为骆驼命名法名称格式
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string HyphenToCamel(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return name;
            }

            string[] array = name.Split('-');
            for(int i = 0; i < array.Length; i++)
            {
                string item = array[i];
                if (item.Length > 0 && char.IsLower(item[0]))
                {
                    char[] chars = item.ToCharArray();
                    chars[0] = char.ToUpper(chars[0]);
                    array[i] = new string(chars);
                }
            }

            return string.Join(string.Empty, array);
        }

        #region 日期

        /// <summary>
        /// 
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string Date(DateOnly date)
        {
            return Date(date, DatePrecise.Day);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="date"></param>
        /// <param name="precise"></param>
        /// <returns></returns>
        public static string Date(DateOnly date, DatePrecise precise)
        {
            switch (precise)
            {
                case DatePrecise.Year:
                    return date.ToString("yyyy");

                case DatePrecise.Month:
                    return date.ToString("yyyy-MM");

                case DatePrecise.Day:
                    return date.ToString("yyyy-MM-dd");

                default:
                    throw new NotSupportedException();
            }
        }

        #endregion

        #region 日期时间及时长

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string DateTime(DateTime dateTime)
        {
            return DateTime(dateTime, DateTimePrecise.Millisecond);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="precise"></param>
        /// <returns></returns>
        public static string DateTime(DateTime dateTime, DateTimePrecise precise)
        {
            switch(precise)
            {
                case DateTimePrecise.Year:
                    return dateTime.ToString("yyyy");

                case DateTimePrecise.Month:
                    return dateTime.ToString("yyyy-MM");

                case DateTimePrecise.Day:
                    return dateTime.ToString("yyyy-MM-dd");

                case DateTimePrecise.Hour:
                    return dateTime.ToString("yyyy-MM-dd HH");

                case DateTimePrecise.Minute:
                    return dateTime.ToString("yyyy-MM-dd HH:mm");

                case DateTimePrecise.Second:
                    return dateTime.ToString("yyyy-MM-dd HH:mm:ss");

                case DateTimePrecise.Millisecond:
                    return dateTime.ToString("yyyy-MM-dd HH:mm:ss,fff");

                default:
                    throw new NotSupportedException();
            }
        }

        #region 格式化时长

        /// <summary>
        /// 格式化时长
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static string TimeSpanLocal(TimeSpan timeSpan)
        {
            if (timeSpan.Days > 0)
            {
                return TimeSpanLocal(timeSpan, TimeUnit.Hour, 0);
            }
            else if (timeSpan.Hours > 0)
            {
                return TimeSpanLocal(timeSpan, TimeUnit.Minute, 0);
            }
            else if (timeSpan.Minutes > 0)
            {
                return TimeSpanLocal(timeSpan, TimeUnit.Second, 0);
            }
            else
            {
                return TimeSpanLocal(timeSpan, TimeUnit.Second, 0);
            }
        }

        /// <summary>
        /// 格式化时长
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <param name="minimumUnit">最小单位</param>
        /// <param name="scale">精度</param>
        /// <returns></returns>
        public static string TimeSpanLocal(TimeSpan timeSpan, TimeUnit minimumUnit, int scale)
        {
            StringBuilder builder = new StringBuilder();

            if (timeSpan.Ticks < 0L)
            {
                builder.Append("-");
                timeSpan = new TimeSpan(-timeSpan.Ticks);
            }

            string formatString = string.Concat("f", Math.Min(100, Math.Max(0, scale)));

            if (minimumUnit == TimeUnit.Day)
            {
                return string.Concat(timeSpan.TotalDays.ToString(formatString), Resources.Enum_Ea_TimeUnit_Day);
            }
            if (timeSpan.Days > 0)
            {
                builder.Append(timeSpan.Days).Append(Resources.Enum_Ea_TimeUnit_Day);
            }

            if (minimumUnit == TimeUnit.Hour)
            {
                return builder.Append((timeSpan.TotalHours - ((long)timeSpan.Days) * 24).ToString(formatString)).Append(Resources.Enum_Ea_TimeUnit_Hour).ToString();
            }
            if (timeSpan.Hours > 0)
            {
                builder.Append(timeSpan.Hours).Append(Resources.Enum_Ea_TimeUnit_Hour);
            }

            if (minimumUnit == TimeUnit.Minute)
            {
                return builder.Append((timeSpan.TotalMinutes - ((long)timeSpan.Days) * 24 * 60 - timeSpan.Hours * 60).ToString(formatString)).Append(Resources.Enum_Ea_TimeUnit_Minute).ToString();
            }
            if (timeSpan.Minutes > 0)
            {
                builder.Append(timeSpan.Minutes).Append(Resources.Enum_Ea_TimeUnit_Minute);
            }

            if (minimumUnit == TimeUnit.Second)
            {
                return builder.Append((timeSpan.TotalSeconds - ((long)timeSpan.Days) * 24 * 60 * 60 - timeSpan.Hours * 60 * 60 - timeSpan.Minutes * 60).ToString(formatString)).Append(Resources.Enum_Ea_TimeUnit_Second).ToString();
            }
            if (timeSpan.Seconds > 0)
            {
                builder.Append(timeSpan.Seconds).Append(Resources.Enum_Ea_TimeUnit_Second);
            }

            if (minimumUnit == TimeUnit.Millisecond)
            {
                return builder.Append((timeSpan.TotalMilliseconds - ((long)timeSpan.Days) * 24 * 60 * 60 * 1000 - timeSpan.Hours * 60 * 60 * 1000 - timeSpan.Minutes * 60 * 1000 - timeSpan.Seconds * 1000).ToString(formatString)).Append(Resources.Enum_Ea_TimeUnit_Millisecond).ToString();
            }
            if (timeSpan.Milliseconds > 0)
            {
                builder.Append(timeSpan.Milliseconds).Append(Resources.Enum_Ea_TimeUnit_Millisecond);
            }

            if (minimumUnit == TimeUnit.Microsecond)
            {
                return builder.Append(((timeSpan.TotalMilliseconds - ((long)timeSpan.Days) * 24 * 60 * 60 * 1000 - timeSpan.Hours * 60 * 60 * 1000 - timeSpan.Minutes * 60 * 1000 - timeSpan.Seconds * 1000 - timeSpan.Milliseconds) * 1000).ToString(formatString)).Append(Resources.Enum_Ea_TimeUnit_Microsecond).ToString();
            }

            return builder.ToString();
        }

        /// <summary>
        /// 格式化时长
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <param name="minimumUnit">最小单位</param>
        /// <param name="scale">精度</param>
        /// <returns></returns>
        public static string TimeSpan(TimeSpan timeSpan, TimeUnit minimumUnit, int scale)
        {
            StringBuilder builder = new StringBuilder();

            if (timeSpan.Ticks < 0L)
            {
                builder.Append("-");
                timeSpan = new TimeSpan(-timeSpan.Ticks);
            }

            string formatString = string.Concat("f", Math.Min(100, Math.Max(0, scale)));

            if (minimumUnit == TimeUnit.Day)
            {
                return string.Concat(timeSpan.TotalDays.ToString(formatString), "d");
            }
            if (timeSpan.Days > 0)
            {
                builder.Append(timeSpan.Days).Append("d");
            }

            if (minimumUnit == TimeUnit.Hour)
            {
                return builder.Append((timeSpan.TotalHours - ((long)timeSpan.Days) * 24).ToString(formatString)).Append("h").ToString();
            }
            if (timeSpan.Hours > 0)
            {
                builder.Append(timeSpan.Hours).Append("h");
            }

            if (minimumUnit == TimeUnit.Minute)
            {
                return builder.Append((timeSpan.TotalMinutes - ((long)timeSpan.Days) * 24 * 60 - timeSpan.Hours * 60).ToString(formatString)).Append("m").ToString();
            }
            if (timeSpan.Minutes > 0)
            {
                builder.Append(timeSpan.Minutes).Append("m");
            }

            if (minimumUnit == TimeUnit.Second)
            {
                return builder.Append((timeSpan.TotalSeconds - ((long)timeSpan.Days) * 24 * 60 * 60 - timeSpan.Hours * 60 * 60 - timeSpan.Minutes * 60).ToString(formatString)).Append("s").ToString();
            }
            if (timeSpan.Seconds > 0)
            {
                builder.Append(timeSpan.Seconds).Append("s");
            }

            if (minimumUnit == TimeUnit.Millisecond)
            {
                return builder.Append((timeSpan.TotalMilliseconds - ((long)timeSpan.Days) * 24 * 60 * 60 * 1000 - timeSpan.Hours * 60 * 60 * 1000 - timeSpan.Minutes * 60 * 1000 - timeSpan.Seconds * 1000).ToString(formatString)).Append("ms").ToString();
            }
            if (timeSpan.Milliseconds > 0)
            {
                builder.Append(timeSpan.Milliseconds).Append("ms");
            }

            if (minimumUnit == TimeUnit.Microsecond)
            {
                return builder.Append(((timeSpan.TotalMilliseconds - ((long)timeSpan.Days) * 24 * 60 * 60 * 1000 - timeSpan.Hours * 60 * 60 * 1000 - timeSpan.Minutes * 60 * 1000 - timeSpan.Seconds * 1000 - timeSpan.Milliseconds) * 1000).ToString(formatString)).Append("us").ToString();
            }

            return builder.ToString();
        }

        /// <summary>
        /// 格式化时长（冒号分隔方式）
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static string TimeSpanWithColon(TimeSpan timeSpan)
        {
            return $"{timeSpan.Days * 24 + timeSpan.Hours}:{timeSpan.Minutes}:{timeSpan.Seconds}";
        }

        #endregion

        /// <summary>
        /// 格式化时刻（最大单位小时）
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static string TimeHour(TimeSpan timeSpan)
        {
            return string.Format("{0}:{1}:{2}.{3}",
                (timeSpan.Days * 24 + timeSpan.Hours).ToString(),
                timeSpan.Minutes.ToString().PadLeft(2, '0'),
                timeSpan.Seconds.ToString().PadLeft(2, '0'),
                timeSpan.Milliseconds.ToString().PadLeft(3, '0'));
        }

        /// <summary>
        /// 格式化时刻（最大单位分钟）
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static string TimeMinute(TimeSpan timeSpan)
        {
            return string.Format("{0}:{1}.{2}",
                (timeSpan.Days * 24 * 60 + timeSpan.Hours * 60 + timeSpan.Minutes).ToString(),
                timeSpan.Seconds.ToString().PadLeft(2, '0'),
                timeSpan.Milliseconds.ToString().PadLeft(3, '0'));
        }

        /// <summary>
        /// 格式化时刻（最大单位秒）
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static string TimeSecond(TimeSpan timeSpan)
        {
            int seconds = Convert.ToInt32(Math.Floor(timeSpan.TotalSeconds));
            string millisecondString = (timeSpan.TotalMilliseconds - seconds * 1000).ToString("000.000");
            return string.Concat(seconds, "'", millisecondString);
        }

        #endregion
    }
}