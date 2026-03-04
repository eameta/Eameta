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
    [GuidAttribute("b0117003-5209-4696-a4f7-353c61b4a3ae")] //037011b009529646a4f7353c61b4a3ae
    public sealed class AutoNumberMonthSegment : AbstractAutoNumberDateTimeSegment
    {
        /// <summary>
        /// 
        /// </summary>
        public override DateTimePrecise Precise
        {
            get { return DateTimePrecise.Month; }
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
            return referenceTime.ToString("MM");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "MM";
        }
    }
}
