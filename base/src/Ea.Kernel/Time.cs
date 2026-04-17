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
using Ea.Data;
using Ea.PlainSerialization;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [TypeAbbreviation(nameof(Time))]
    public struct Time: IComparable, IComparable<Time>
    {
        private const char SEPARATOR_CHAR = ':';
        private const string SEPARATOR = ":";

        private readonly byte hour;
        private readonly byte minute;
        private readonly byte second;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="hour"></param>
        /// <param name="minute"></param>
        /// <param name="second"></param>
        public Time(byte hour, byte minute, byte second)
        {
            this.hour = Math.Min(hour, (byte)23);
            this.minute = Math.Min(minute, (byte) 59);
            this.second = Math.Min(second, (byte)59);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataTime"></param>
        public Time(DateTime dataTime)
        {
            hour = (byte)dataTime.Hour;
            minute = (byte)dataTime.Minute;
            second = (byte)dataTime.Second;
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Second
        {
            get { return second; }
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Minute
        {
            get { return minute; }
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Hour
        {
            get { return hour; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public DateTime ToDateTime(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, Hour, Minute, Second);
        }

        #region 操作符重载

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time1"></param>
        /// <param name="time2"></param>
        /// <returns></returns>
        public static bool operator ==(Time time1, Time time2)
        {
            return time1.Hour == time2.Hour && time1.Minute == time2.Minute && time1.Second == time2.Second;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time1"></param>
        /// <param name="time2"></param>
        /// <returns></returns>
        public static bool operator !=(Time time1, Time time2)
        {
            return time1.Hour != time2.Hour || time1.Minute != time2.Minute || time1.Second != time2.Second;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time1"></param>
        /// <param name="time2"></param>
        /// <returns></returns>
        public static bool operator >(Time time1, Time time2)
        {
            return time1.Hour > time2.Hour
                     || (time1.Hour == time2.Hour
                          && time1.Minute > time2.Minute
                          || (time1.Minute == time2.Minute
                                && time1.Second > time2.Second));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time1"></param>
        /// <param name="time2"></param>
        /// <returns></returns>
        public static bool operator >=(Time time1, Time time2)
        {
            return time1.Hour > time2.Hour
                     || (time1.Hour == time2.Hour
                          && time1.Minute > time2.Minute
                          || (time1.Minute == time2.Minute
                                && time1.Second >= time2.Second));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time1"></param>
        /// <param name="time2"></param>
        /// <returns></returns>
        public static bool operator <(Time time1, Time time2)
        {
            return time1.Hour < time2.Hour
                     || (time1.Hour == time2.Hour
                          && time1.Minute < time2.Minute
                          || (time1.Minute == time2.Minute
                                && time1.Second < time2.Second));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time1"></param>
        /// <param name="time2"></param>
        /// <returns></returns>
        public static bool operator <=(Time time1, Time time2)
        {
            return time1.Hour < time2.Hour
                     || (time1.Hour == time2.Hour
                          && time1.Minute < time2.Minute
                          || (time1.Minute == time2.Minute
                                && time1.Second <= time2.Second));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is Time)
            {
                Time time = (Time)obj;
                return time.Hour == Hour && time.Minute == Minute && time.Second == Second;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return Hour.GetHashCode() ^ Minute.GetHashCode() ^ Second.GetHashCode();
        }

        #endregion

        #region IComparable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        int IComparable<Time>.CompareTo(Time other)
        {
            if (Hour > other.Hour)
            {
                return 1;
            }
            if (Hour < other.Hour)
            {
                return -1;
            }

            if (Minute > other.Minute)
            {
                return 1;
            }
            if (Minute < other.Minute)
            {
                return -1;
            }

            return Comparer<byte>.Default.Compare(Second, other.Second);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        int IComparable.CompareTo(object obj)
        {
            if (obj == null)
            {
                return 1;
            }
            if (!(obj is Time))
            {
                throw new ArgumentException("");
            }

            Time other = (Time) obj;

            if (Hour > other.Hour)
            {
                return 1;
            }
            if (Hour < other.Hour)
            {
                return -1;
            }

            if (Minute > other.Minute)
            {
                return 1;
            }
            if (Minute < other.Minute)
            {
                return -1;
            }

            return Comparer<byte>.Default.Compare(Second, other.Second);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Concat(Hour, SEPARATOR, Minute, SEPARATOR, Second);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Time Parse(string text)
        {
            ArgumentValidation.CheckNull("text", text);
            return InnerParse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static Time InnerParse(string text)
        {
            int firstIndex = text.IndexOf(SEPARATOR_CHAR);
            int secondaryIndex = text.IndexOf(SEPARATOR_CHAR, firstIndex + 1);
            if (firstIndex < 0 || secondaryIndex < 0)
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Time_InvalidFormat, text));
            }
            return new Time(Byte.Parse(text.Substring(0, firstIndex)),
                                 Byte.Parse(text.Substring(firstIndex + 1, secondaryIndex - firstIndex - 1)),
                                 Byte.Parse(text.Substring(secondaryIndex + 1)));
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<Time>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, Time value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override Time Deserialize(Kernel kernel, string text)
            {
                return InnerParse(text);
            }
        }

        #endregion
    }
}
