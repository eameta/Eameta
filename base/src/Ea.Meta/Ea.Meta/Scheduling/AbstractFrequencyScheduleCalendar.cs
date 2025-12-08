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
    public abstract class AbstractFrequencyScheduleCalendar: ScheduleCalendar
    {
        private int frequency;

        /// <summary>
        /// 
        /// </summary>
        public int Frequency
        {
            get => frequency > 0 ? frequency : 1;
            set => frequency = value;
        }
    }
}
