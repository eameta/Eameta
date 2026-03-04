using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public sealed class TimeSegment
    {
        private readonly Time start;
        private readonly Time end;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public TimeSegment(Time start, Time end)
        {
            if (start > end)
            {
                this.start = start;
                this.end = end;
            }
            else
            {
                this.start = end;
                this.end = start;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Time Start
        {
            get { return start; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Time End
        {
            get { return end; }
        }
    }
}
