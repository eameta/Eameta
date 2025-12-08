using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class ScheduleCalendar
    {
        /// <summary>
        /// 起始时间
        /// </summary>
        public DateTime Start
        {
            get;
            set;
        }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime End
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetBrief(IRunningContext runningContext)
        {
            return null;
        }
    }
}
