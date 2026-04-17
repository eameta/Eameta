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
using System.Text;
using Ea.Data;

namespace Ea
{
    /// <summary>
    /// 时间范围
    /// </summary>
    [Serializable]
    public sealed class DateTimeRange
    {
        private readonly DateTime start;
        private readonly DateTime end;

        /// <summary>
        /// 时间范围
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public DateTimeRange(DateTime start, DateTime end)
        {
            if (start > end)
            {
                this.start = end;
                this.end = start;
            }
            else
            {
                this.start = start;
                this.end = end;
            }
        }

        /// <summary>
        /// 起始时间
        /// </summary>
        public DateTime Start
        {
            get { return start; }
        }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime End
        {
            get { return end; }
        }

        /// <summary>
        /// 是否全范围（即最小值到最大值）
        /// </summary>
        /// <returns></returns>
        public bool IsFull()
        {
            return Start <= DateTimeUtil.MinValue && End >= DateTimeUtil.MaxValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public bool Contains(DateTime dateTime)
        {
            return start <= dateTime && dateTime <= end;
        }

        /// <summary>
        /// 当前时间范围是否与目标时间范围重叠
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool IsOverlapped(DateTimeRange target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);
            return Contains(target.Start) || Contains(target.End) || target.Contains(end);
        }

        /// <summary>
        /// 获取交集
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public DateTimeRange Intersect(DateTimeRange target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);
            if (target.Start >= Start)
            {
                if (target.End <= End)
                {
                    return target;
                }
                return target.Start > End ? null : new DateTimeRange(target.Start, End);
            }

            if (target.End < Start)
            {
                return null;
            }
            return target.end < End ? new DateTimeRange(Start, target.End) : this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            DateTimeRange target = obj as DateTimeRange;
            if (target == null)
            {
                return false;
            }

            return target.Start == Start && target.End == End;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return Start.GetHashCode() ^ End.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="precise"></param>
        /// <returns></returns>
        public string ToString(DateTimePrecise precise)
        {
            return String.Format("{0}/{1}", Formatter.DateTime(Start, precise), Formatter.DateTime(End, precise));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTimeRange CreateMonth(DateTime dateTime)
        {
            DateTime start = dateTime.Date.AddDays(1 - dateTime.Day);
            DateTime end = start.AddMonths(1).AddSeconds(-1);
            return new DateTimeRange(start, end);
        }

        /// <summary>
        /// 创建给定日期所在年的时间段
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTimeRange CreateYear(DateTime dateTime)
        {
            DateTime start = new DateTime(dateTime.Year, 1, 1);
            DateTime end = start.AddYears(1).AddSeconds(-1);
            return new DateTimeRange(start, end);
        }

        /// <summary>
        /// 解析文本为时间范围
        /// </summary>
        /// <param name="text"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static DateTimeRange Parse(string text, string separator)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return new DateTimeRange(DateTimeUtil.MinValue, DateTimeUtil.MaxValue);
            }

            string[] parts = text.Split(separator ?? "/");
            if (parts.Length != 2)
            {
                throw new ArgumentOutOfRangeException(nameof(text), text, "Invalid format.");
            }

            try
            {
                DateTime start = DateTime.Parse(parts[0].Trim());
                DateTime end = DateTime.Parse(parts[1].Trim());
                return new DateTimeRange(start, end);
            }
            catch(Exception ex)
            {
                throw new ArgumentOutOfRangeException($"Invalid format: \"{text}\".", ex);
            }
        }
    }
}
