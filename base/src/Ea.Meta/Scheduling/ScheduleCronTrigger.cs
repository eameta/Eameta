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

using Ea.Xml;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("50b87b03-c99a-4182-baf3-931b9e050c47")] //037bb8509ac98241baf3931b9e050c47
    public sealed class ScheduleCronTrigger: ScheduleTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        public string Second
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Minute
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hour
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DayOfMonth
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Month
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DayOfWeek
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Year
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetBriefImpl(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder(runningContext.GetString(GetType())).Append(" - ")
                .Append($"{GetBrief(Year)}年")
                .Append($"{GetBrief(Month)}月");

            if (DayOfWeek != "?")
            {
                switch (DayOfWeek)
                {
                    case "0":
                        builder.Append($"星期天");
                        break;
                    case "1":
                        builder.Append($"星期一");
                        break;
                    case "2":
                        builder.Append($"星期二");
                        break;
                    case "3":
                        builder.Append($"星期三");
                        break;
                    case "4":
                        builder.Append($"星期四");
                        break;
                    case "5":
                        builder.Append($"星期五");
                        break;
                    case "6":
                        builder.Append($"星期六");
                        break;
                    default:
                        builder.Append($"{DayOfWeek}星期");
                        break;

                }
            }
            else if (DayOfMonth != "?")
            {
                switch (DayOfMonth)
                {
                    case "L":
                        builder.Append("最后一天");
                        break;

                    case "*":
                        builder.Append("每日");
                        break;

                    default:
                        builder.Append($"{DayOfMonth}日");
                        break;
                }
            }

            builder.Append($"{GetBrief(Hour)}时")
                .Append($"{GetBrief(Minute)}分")
                .Append($"{GetBrief(Second)}秒");

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        private static string GetBrief(string segment)
        {
            return segment == "*" ? "每" : segment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        /// <param name="jobDetail"></param>
        /// <param name="scheduleTime"></param>
        /// <param name="triggerBuilder"></param>
        protected override void ProcessBuilder(IRunningContext runningContext, IScheduler scheduler, IJobDetail jobDetail, ScheduleTime scheduleTime, TriggerBuilder triggerBuilder)
        {
            triggerBuilder.WithCronSchedule($"{Second} {Minute} {Hour} {DayOfMonth} {Month} {DayOfWeek} {Year}");
        }
    }
}
