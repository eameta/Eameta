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
    [GuidAttribute("af117003-a9ca-40fc-8475-3dbb510c191b")] //037011afcaa9fc4084753dbb510c191b
    public sealed class AutoNumberDaySegment : AbstractAutoNumberDateTimeSegment
    {
        /// <summary>
        /// 
        /// </summary>
        public override DateTimePrecise Precise
        {
            get { return DateTimePrecise.Day; }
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
            return referenceTime.ToString("dd");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "dd";
        }
    }
}
