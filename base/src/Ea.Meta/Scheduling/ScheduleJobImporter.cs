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
    sealed class ScheduleJobImporter : IJobImporter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        public void Process(IRunningContext runningContext, IScheduler scheduler)
        {
            foreach(Schedule schedule in runningContext.Service<IScheduleService>().Schedules)
            {
                schedule.AddSchedule(runningContext, scheduler);
            }
        }
    }
}
