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

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要周期的三个纯函数：对齐起点、下一周期、切成闭区间。
    /// 语义必须稳定：这里错一小时，整个摘要就会多算或少算一天。
    /// </summary>
    public static class DigestPeriodUtility
    {
        /// <summary>
        /// 把任意时间对齐到所在周期的起点。
        /// 周以周日为起点（与源系统一致）。
        /// </summary>
        /// <param name="period"></param>
        /// <param name="anyTimeInPeriod"></param>
        /// <returns></returns>
        public static DateTime GetStartingTime(DigestPeriod period, DateTime anyTimeInPeriod)
        {
            switch (period)
            {
                case DigestPeriod.Day:
                    return anyTimeInPeriod.Date;

                case DigestPeriod.Week:
                    return anyTimeInPeriod.Date.AddDays(-(int)anyTimeInPeriod.DayOfWeek);

                case DigestPeriod.Month:
                    return new DateTime(anyTimeInPeriod.Year, anyTimeInPeriod.Month, 1);

                case DigestPeriod.Quarter:
                    return new DateTime(
                        anyTimeInPeriod.Year,
                        anyTimeInPeriod.Month - ((anyTimeInPeriod.Month - 1) % 3),
                        1);

                case DigestPeriod.Year:
                    return new DateTime(anyTimeInPeriod.Year, 1, 1);

                default:
                    throw new NotSupportedException(period.ToString());
            }
        }

        /// <summary>
        /// 下一个周期的起点
        /// </summary>
        /// <param name="period"></param>
        /// <param name="startingTime"></param>
        /// <returns></returns>
        public static DateTime NextTime(DigestPeriod period, DateTime startingTime)
        {
            switch (period)
            {
                case DigestPeriod.Day:
                    return startingTime.AddDays(1);
                case DigestPeriod.Week:
                    return startingTime.AddDays(7);
                case DigestPeriod.Month:
                    return startingTime.AddMonths(1);
                case DigestPeriod.Quarter:
                    return startingTime.AddMonths(3);
                case DigestPeriod.Year:
                    return startingTime.AddYears(1);
                default:
                    throw new NotSupportedException(period.ToString());
            }
        }

        /// <summary>
        /// 把周期切成闭区间 [Start, End]，End 为周期的最后一刻（下一周期起点减一个 tick）
        /// </summary>
        /// <param name="period"></param>
        /// <param name="anyTimeInPeriod"></param>
        /// <returns></returns>
        public static DateTimeSegment ParsePeriod(DigestPeriod period, DateTime anyTimeInPeriod)
        {
            DateTime start = GetStartingTime(period, anyTimeInPeriod);
            DateTime end = NextTime(period, start).AddTicks(-1);
            return new DateTimeSegment(start, end);
        }

        /// <summary>
        /// 是否为边界时间（不属于任何周期片段）。
        /// 来源表的时间字段可能为空（MinValue）或为哨兵值（MaxValue）；
        /// 若把它们当作正常时间标脏，状态表两端会各产生一个垃圾片段，
        /// 片段区间被拉成 [0001-01-01, 9999-01-01]，后续补齐会直接内存溢出。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsMarginal(DateTime value)
        {
            return value == DateTime.MinValue
                   || value == DateTime.MaxValue
                   || value >= DateTime.MaxValue.Date;
        }

        /// <summary>
        /// 是否为边界时间（DateTimeOffset 版本）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsMarginal(DateTimeOffset value)
        {
            return IsMarginal(value.DateTime);
        }
    }
}
