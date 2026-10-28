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
using System.Diagnostics;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Expressive.SystemParameters;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class DateTimeUtil
    {
        /// <summary>
        /// 最小值系统参数名
        /// </summary>
        public static readonly string MinValueParameterName = AbstractSystemParameter.BuildName(typeof(MinDateTimeParameter));

        /// <summary>
        /// 最大值系统参数名
        /// </summary>
        public static readonly string MaxValueParameterName = AbstractSystemParameter.BuildName(typeof(MaxDateTimeParameter));

        /// <summary>
        /// 易元平台的生日（用于系统中的一些计算参考，如：计数器起始点，版本简化计算方法等）
        /// </summary>
        public static readonly DateTime EametaBirthday = new DateTime(2012, 5, 7);

        /// <summary>
        /// Unix时间戳起始时间
        /// </summary>
        public static readonly DateTime UnixTimestampStart = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// 一毫秒
        /// </summary>
        public static readonly TimeSpan OneMillisecond = new TimeSpan(0, 0, 0, 0, 1);

        /// <summary>
        /// 一秒
        /// </summary>
        public static readonly TimeSpan OneSecond = new TimeSpan(0, 0, 1);

        /// <summary>
        /// 一分钟
        /// </summary>
        public static readonly TimeSpan OneMinute = new TimeSpan(0, 1, 0);

        /// <summary>
        /// 一小时
        /// </summary>
        public static readonly TimeSpan OneHour = new TimeSpan(1, 0, 0);

        /// <summary>
        /// 一天
        /// </summary>
        public static readonly TimeSpan OneDay = new TimeSpan(1, 0, 0, 0);

        /// <summary>
        /// 一秒的滴答数
        /// </summary>
        public static readonly long OneSecondTicks = new TimeSpan(0, 0, 1).Ticks;

        /// <summary>
        /// 一毫秒的滴答数
        /// </summary>
        public static readonly long OneMillisecondTicks = new TimeSpan(0, 0, 0, 0, 1).Ticks;

        /// <summary>
        /// 提供精度舍入到秒的低精度时间
        /// </summary>
        /// <returns></returns>
        public static DateTime Now()
        {
            DateTime now = DateTime.Now;
            return new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
        }

        /// <summary>
        /// 提供精度舍入到秒的低精度时间（带本机时区偏移），用于直接赋给 DateTimeOffset 类型的值
        /// </summary>
        /// <returns></returns>
        public static DateTimeOffset NowOffset()
        {
            return ToDateTimeOffset(Now());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="precise"></param>
        /// <returns></returns>
        public static TimeSpan GetUnit(DateTimePrecise precise)
        {
            switch(precise)
            {
                case DateTimePrecise.Second:
                    return OneSecond;

                case DateTimePrecise.Day:
                    return OneDay;

                case DateTimePrecise.Hour:
                    return OneHour;

                case DateTimePrecise.Millisecond:
                    return OneMillisecond;

                case DateTimePrecise.Minute:
                    return OneMinute;

                default:
                    throw new NotSupportedException(precise.ToString());
            }
        }

        /// <summary>
        /// 目标值精度范围的最大值（精度只支持到秒）
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="precise"></param>
        /// <returns></returns>
        public static DateTime GetPreciseMaxLimit(DateTime dateTime, DateTimePrecise precise)
        {
            switch (precise)
            {
                case DateTimePrecise.Month:
                    return DateTimeRange.CreateMonth(dateTime).End;

                case DateTimePrecise.Day:
                    return ChangeTime(dateTime, UsualTime.Max);

                case DateTimePrecise.Year:
                    return DateTimeRange.CreateYear(dateTime).End;

                case DateTimePrecise.Hour:
                    return dateTime.Date.Add(new TimeSpan(dateTime.Hour, 59, 59));

                case DateTimePrecise.Minute:
                    return dateTime.Date.Add(new TimeSpan(dateTime.Hour, dateTime.Minute, 59));

                case DateTimePrecise.Second:
                    return DateTimeType.Default.Regular(dateTime);

                default:
                    throw new NotSupportedException(precise.ToString());
            }
        }

        /// <summary>
        /// 舍入给定时间的精度到秒
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        [Obsolete]
        public static DateTime Round(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
        }

        /// <summary>
        /// 将 DateTime 安全转换为 DateTimeOffset。
        /// 非 Utc 时间按本地时区处理；最小/最大时间等边界值（如空值哨兵）按本地时区会越界，退回 UTC。
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTimeOffset ToDateTimeOffset(DateTime dateTime)
        {
            if (dateTime.Kind == DateTimeKind.Utc)
            {
                return new DateTimeOffset(dateTime);
            }

            // 边界值：本地时区偏移会导致超出 DateTimeOffset 范围，直接按 UTC 处理（保留墙钟时间）
            // 注意：Kind 为 Local 的值不能与 TimeSpan.Zero 组合（DateTimeOffset 构造函数会抛
            // ArgumentException：本地 dateTime 参数的 UTC 偏移量与 offset 参数不匹配），故先归为 Unspecified
            if (dateTime <= DateTime.MinValue.AddDays(1) || dateTime >= DateTime.MaxValue.AddDays(-1))
            {
                return new DateTimeOffset(DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified), TimeSpan.Zero);
            }

            return dateTime.Kind == DateTimeKind.Local
                ? new DateTimeOffset(dateTime)
                : new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
        }

        /// <summary>
        /// 获取高精度时间，通过API调用获得
        /// </summary>
        /// <returns></returns>
        public static DateTime PreciseNow()
        {
            return PreciseTime.GetExactNow();
        }

        /// <summary>
        /// 获取高精度时间，通过API调用获得
        /// </summary>
        /// <returns></returns>
        public static DateTime PreciseNowUtc()
        {
            return PreciseTime.GetExactNowUtc();
        }

        /// <summary>
        /// 获取从易元平台诞生到现在的滴答数（每微秒10个滴答，每秒钟有1千万个滴答），本方法用于提供计数器起点。
        /// 当系统时间异常（小于易元平台诞生时间时），采用当前系统时间的滴答数。
        /// </summary>
        /// <returns></returns>
        public static long GetTicksFromBirthday()
        {
            DateTime now = PreciseTime.GetExactNowUtc().ToLocalTime();
            long ticks = (now - EametaBirthday).Ticks;
            if (ticks < 0L)
            {
                ticks = 0L;
            }
            return ticks;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime1"></param>
        /// <param name="dateTime2"></param>
        /// <returns></returns>
        public static DateTime Max(DateTime dateTime1, DateTime dateTime2)
        {
            return dateTime1 > dateTime2 ? dateTime1 : dateTime2;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime1"></param>
        /// <param name="dateTime2"></param>
        /// <returns></returns>
        public static DateTime Min(DateTime dateTime1, DateTime dateTime2)
        {
            return dateTime1 > dateTime2 ? dateTime2 : dateTime1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime1"></param>
        /// <param name="dateTime2"></param>
        /// <returns></returns>
        public static DateTimeOffset Max(DateTimeOffset dateTime1, DateTimeOffset dateTime2)
        {
            return dateTime1 > dateTime2 ? dateTime1 : dateTime2;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime1"></param>
        /// <param name="dateTime2"></param>
        /// <returns></returns>
        public static DateTimeOffset Min(DateTimeOffset dateTime1, DateTimeOffset dateTime2)
        {
            return dateTime1 > dateTime2 ? dateTime2 : dateTime1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="usualTime"></param>
        /// <returns></returns>
        public static DateTime ChangeTime(DateTime dateTime, UsualTime usualTime)
        {
            switch(usualTime)
            {
                case UsualTime.None:
                    return dateTime;

                case UsualTime.Min:
                    return dateTime.Date;

                case UsualTime.BeforeNoon:
                    return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 11, 59, 59);

                case UsualTime.Noon:
                    return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 12, 0, 0);

                case UsualTime.Max:
                    return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 23, 59, 59);

                default:
                    throw new NotSupportedException();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static long GetUnixTimestamp(DateTime dateTime)
        {
            return Convert.ToInt64(Math.Round((dateTime.ToUniversalTime() - UnixTimestampStart).TotalSeconds));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public static DateTime FromUnixTimestamp(long timestamp)
        {
            return UnixTimestampStart.AddSeconds(timestamp).ToLocalTime();
        }

        /// <summary>
        /// 前一秒
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime Previous(DateTime dateTime)
        {
            return dateTime.AddSeconds(-1);
        }

        /// <summary>
        /// 后一秒
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime Next(DateTime dateTime)
        {
            return dateTime.AddSeconds(1);
        }

        #region 周计算（与应用设置相关）

        /// <summary>
        /// 获取指定时间在一周中的索引位置
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static int GetIndexOfWeek(IRunningContext runningContext, DateTime dateTime)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<ICalendarSettingsService>().Model.GetIndexOfWeek(dateTime);
        }

        /// <summary>
        /// 获取指定时间的周初
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime GetWeekStart(IRunningContext runningContext, DateTime dateTime)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<ICalendarSettingsService>().Model.GetWeekStart(dateTime);
        }

        #endregion

        #region 获取精确时间的封装

        /// <summary>
        /// 获取精确时间的本地调用封装
        /// </summary>
        private static class PreciseTime
        {
            private readonly static DateTime startUtc;
            private readonly static long startTicks;

            /// <summary>
            /// 
            /// </summary>
            static PreciseTime()
            {
                startTicks = StopwatchUtil.GetTicks();
                startUtc = DateTime.UtcNow;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            /// <remarks>
            /// 这个返回的不是真正的精确时间，但时间与时间的差是精确的。
            /// GetExactNow与DateTime.Now的偏差比DateTime.Now的精度还要小，所以虽然非精确，但精度比DateTime.Now要高。
            /// </remarks>
            public static DateTime GetExactNowUtc()
            {
                return startUtc.AddTicks(StopwatchUtil.GetTicks() - startTicks);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            /// <remarks>
            /// 这个返回的不是真正的精确时间，但时间与时间的差是精确的。
            /// GetExactNow与DateTime.Now的偏差比DateTime.Now的精度还要小，所以虽然非精确，但精度比DateTime.Now要高。
            /// </remarks>
            public static DateTime GetExactNow()
            {
                return startUtc.ToLocalTime().AddTicks(StopwatchUtil.GetTicks() - startTicks);
            }
        }

        #endregion
    }
}