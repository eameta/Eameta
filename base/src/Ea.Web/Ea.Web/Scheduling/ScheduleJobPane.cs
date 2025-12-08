using Ea.Scheduling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ScheduleJobPane : AbstractJobPane
    {
        /// <summary>
        /// 
        /// </summary>
        public ScheduleJobPane(): base(nameof(UsualJobGroup.Schedule))
        {
        }
    }
}
