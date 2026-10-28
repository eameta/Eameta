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
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 日历设置
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("05c57603-e00e-421f-b6e1-91bc04b591f0")] //0376c5050ee01f42b6e191bc04b591f0
    public sealed class CalendarSettings : AbstractSingletonMetaModel
    {
        /// <summary>
        /// 是否将星期天作为每周的第一天
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool SundayIsFirstDay
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 每年第一周规则
        /// </summary>
        [XmlIgnoreValue(CalendarWeekRule.FirstFourDayWeek)]
        public CalendarWeekRule CalendarWeekRule
        {
            get;
            set;
        } = CalendarWeekRule.FirstFourDayWeek;

        /// <summary>
        /// 
        /// </summary>
        public Calendar Calendar
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取指定时间在一周中的索引位置
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public int GetIndexOfWeek(DateOnly date)
        {
            if (SundayIsFirstDay)
            {
                return (int)date.DayOfWeek;
            }
            else
            {
                return (date.DayOfYear + 6) % 7;
            }
        }

        /// <summary>
        /// 获取指定时间在一周中的索引位置
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public int GetIndexOfWeek(DateTime dateTime)
        {
            if (SundayIsFirstDay)
            {
                return (int)dateTime.DayOfWeek;
            }
            else
            {
                return ((int)dateTime.DayOfYear + 6) % 7;
            }
        }

        /// <summary>
        /// 获取指定日期所在周在一年中的周数，从1开始
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public int GetWeekOfYear(DateOnly date)
        {
            return Calendar.GetWeekOfYear(date.ToDateTime(TimeOnly.MinValue), CalendarWeekRule, SundayIsFirstDay ? DayOfWeek.Sunday : DayOfWeek.Monday);
        }

        /// <summary>
        /// 获取指定日期所在周在一年中的周数，从1开始
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public int GetWeekOfYear(DateTime dateTime)
        {
            return Calendar.GetWeekOfYear(dateTime, CalendarWeekRule, SundayIsFirstDay ? DayOfWeek.Sunday : DayOfWeek.Monday);
        }

        /// <summary>
        /// 获取指定日期的周初
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public DateOnly GetWeekStart(DateOnly date)
        {
            if (SundayIsFirstDay)
            {
                return date.AddDays(-(int)date.DayOfWeek);
            }
            else
            {
                return date.AddDays(date.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)date.DayOfWeek);
            }
        }

        /// <summary>
        /// 获取指定日期的周初
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public DateTime GetWeekStart(DateTime dateTime)
        {
            if (SundayIsFirstDay)
            {
                return dateTime.Date.AddDays(-(int)dateTime.DayOfWeek);
            }
            else
            {
                return dateTime.Date.AddDays(dateTime.DayOfWeek == DayOfWeek.Sunday ? -6 : 1 - (int)dateTime.DayOfWeek);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);
        }
    }
}
