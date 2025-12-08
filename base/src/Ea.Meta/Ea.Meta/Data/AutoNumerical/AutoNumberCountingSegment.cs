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
    [GuidAttribute("a3117003-471f-4087-8a17-15d1011b7551")] //037011a31f4787408a1715d1011b7551
    public sealed class AutoNumberCountingSegment: AutoNumberSegment
    {
        private char paddingChar = '0';

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsCountingReference
        {
            get { return false; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        public override char PaddingChar
        {
            get { return paddingChar; }
            set { paddingChar = value; }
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
            return Plain.Serialize(autoNumberContext.Increase(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return new string('n', Length);
        }
    }
}
