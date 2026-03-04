using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    [DisallowConcurrentExecution]
    sealed class ScheduleJob : AbstractJob
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        protected override void Execute(IJobExecutionContext context)
        {
            Comb scheduleId = Plain.DeserializeComb((string)context.MergedJobDataMap[nameof(Schedule.Id)]);

            Schedule schedule;
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(ScheduleJob)))
            {
                schedule = runningContext.Service<IScheduleService>().Get(scheduleId);

                using(ITransactionalRunningContext trc = runningContext.BeginTransaction($"执行{runningContext.GetString(typeof(Schedule))}：{schedule.GetDesigningDisplayName(runningContext)}。"))
                {
                    schedule.Execute(trc, context);
                }
            }
        }
    }
}
