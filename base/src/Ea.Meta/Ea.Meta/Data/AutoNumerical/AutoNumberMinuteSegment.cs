using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("afd47103-c076-4b94-9816-045569227930")] //0371d4af76c0944b9816045569227930
    public sealed class AutoNumberMinuteSegment : AbstractAutoNumberDateTimeSegment
    {
        /// <summary>
        /// 
        /// </summary>
        public override DateTimePrecise Precise
        {
            get { return DateTimePrecise.Minute; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="referenceTime"></param>
        /// <param name="autoNumberContext"></param>
        /// <returns></returns>
        protected override string EvaluateImpl(IRunningContext runningContext, Edata data, DateTime referenceTime, AutoNumberContext autoNumberContext)
        {
            return referenceTime.ToString("mm");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "mm";
        }
    }
}
