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
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class PollingJobDescriptionAttribute: Attribute
    {
        /// <summary>
        /// 间隔小时数
        /// </summary>
        public int Hours
        {
            get;
            set;
        }

        /// <summary>
        /// 间隔分钟数
        /// </summary>
        public int Minutes
        {
            get;
            set;
        }

        /// <summary>
        /// 间隔秒数
        /// </summary>
        public int Seconds
        {
            get;
            set;
        }
    }
}
