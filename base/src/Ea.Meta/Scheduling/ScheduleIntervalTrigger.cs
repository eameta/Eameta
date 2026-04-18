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
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9e2b7c03-eff4-422c-a286-fb1a67b9e008")] //037c2b9ef4ef2c42a286fb1a67b9e008
    public class ScheduleIntervalTrigger : ScheduleTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Hours
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Minutes
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Seconds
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
            TimeSpan timeSpan = new TimeSpan(Hours, Minutes, Seconds);
            string timeSpanText;
            if (Seconds == 0)
            {
                if (Minutes == 0)
                {
                    timeSpanText = Formatter.TimeHour(timeSpan);
                }
                else
                {
                    timeSpanText = Formatter.TimeSpan(timeSpan, TimeUnit.Minute, 0);
                }
            }
            else
            {
                timeSpanText = Formatter.TimeSpan(timeSpan, TimeUnit.Second, 0);
            }
            
            return $"{runningContext.GetString(GetType())} - 每隔{timeSpanText}触发";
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
            TimeSpan timeSpan = new TimeSpan(Hours, Minutes, Seconds);
            triggerBuilder.WithSimpleSchedule(x => x.WithInterval(timeSpan).RepeatForever());
        }
    }
}
