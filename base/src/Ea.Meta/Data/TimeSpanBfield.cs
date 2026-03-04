using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 时长业务元素，精确到秒，时间跨度大约68年
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(Int32Type))]
    [XmlSerializable]
    [GuidAttribute("550f7503-0394-4ba9-871f-babb77c150d0")] //03750f559403a94b871fbabb77c150d0
    public sealed class TimeSpanBfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            TimeSpan timeSpan = new TimeSpan(0, 0, (int)value);
            if (timeSpan.Days > 0)
            {
                return Formatter.TimeSpanLocal(timeSpan, TimeUnit.Hour, 0);
            }
            else if (timeSpan.Hours > 0)
            {
                return Formatter.TimeSpanLocal(timeSpan, TimeUnit.Minute, 0);
            }
            else if (timeSpan.Minutes > 0)
            {
                return Formatter.TimeSpanLocal(timeSpan, TimeUnit.Second, 0);
            }
            else
            {
                return Formatter.TimeSpanLocal(timeSpan, TimeUnit.Second, 0);
            }
        }
    }
}
