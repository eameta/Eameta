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

namespace Ea.Confluences
{
    /// <summary>
    /// 闭区间时间段：<see cref="Start"/> 与 <see cref="End"/> 都包含在内。
    /// 与平台其它"时间段"语义保持一致，End 取周期的最后一刻（下一周期起点减一个 tick）。
    /// </summary>
    public sealed class DateTimeSegment
    {
        /// <summary>
        /// 创建 <see cref="DateTimeSegment"/> 对象。
        /// </summary>
        /// <param name="start">起始时间（含）</param>
        /// <param name="end">结束时间（含）</param>
        public DateTimeSegment(DateTime start, DateTime end)
        {
            if (end < start)
            {
                throw new ArgumentOutOfRangeException(nameof(end), end, "时间段的结束时间不能早于起始时间。");
            }

            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// 起始时间（含）
        /// </summary>
        public DateTime Start { get; }

        /// <summary>
        /// 结束时间（含）
        /// </summary>
        public DateTime End { get; }

        /// <summary>
        /// 判断指定时间是否落在本时间段内
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(DateTime value)
        {
            return value >= this.Start && value <= this.End;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return this.Start.ToString("yyyy-MM-dd HH:mm:ss.fffffff")
                + " ~ "
                + this.End.ToString("yyyy-MM-dd HH:mm:ss.fffffff");
        }
    }
}
