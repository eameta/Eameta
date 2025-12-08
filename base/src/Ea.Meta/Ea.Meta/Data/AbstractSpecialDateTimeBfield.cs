using System;
using System.Runtime.InteropServices;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 系统时间字段基类
    /// </summary>
    public abstract class AbstractSystemDateTimeBfield : AbstractDateTimeBfield, IAutoBfield
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override DateTimePrecise EditingPrecise
        {
            get { return DateTimePrecise.Second; }
            set {}
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override UsualTime FixedTime
        {
            get { return UsualTime.None; }
            set { }
        }
    }
}