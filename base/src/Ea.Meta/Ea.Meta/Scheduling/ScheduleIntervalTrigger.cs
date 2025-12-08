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
        public int Hours
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Minutes
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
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
            return $"{runningContext.GetString(GetType())} - 每隔{Formatter.TimeSpan(timeSpan, TimeUnit.Second, 0)}触发";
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
