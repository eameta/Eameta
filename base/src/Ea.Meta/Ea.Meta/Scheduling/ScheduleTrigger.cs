using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 调度任务触发
    /// </summary>
    public abstract class ScheduleTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetBrief(IRunningContext runningContext)
        {
            return GetBriefImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract string GetBriefImpl(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        /// <param name="jobDetail"></param>
        /// <param name="scheduleTime"></param>
        /// <returns></returns>
        internal TriggerBuilder CreateBuilder(IRunningContext runningContext, IScheduler scheduler, IJobDetail jobDetail, ScheduleTime scheduleTime)
        {
            TriggerBuilder triggerBuilder = TriggerBuilder.Create();
            triggerBuilder.WithIdentity(scheduleTime.Id.ToString(), nameof(UsualJobGroup.Schedule)).ForJob(jobDetail);
            ProcessBuilder(runningContext, scheduler, jobDetail, scheduleTime, triggerBuilder);
            return triggerBuilder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        /// <param name="jobDetail"></param>
        /// <param name="scheduleTime"></param>
        /// <param name="triggerBuilder"></param>
        protected abstract void ProcessBuilder(IRunningContext runningContext, IScheduler scheduler, IJobDetail jobDetail, ScheduleTime scheduleTime, TriggerBuilder triggerBuilder);
    }
}
