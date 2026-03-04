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
    public abstract class AbstractAutoNumberDateTimeSegment : AutoNumberSegment
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override int Length
        {
            get { return 2; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override char PaddingChar
        {
            get { return base.PaddingChar; }
            set { base.PaddingChar = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsRightPadded
        {
            get { return base.IsRightPadded; }
            set { base.IsRightPadded = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract DateTimePrecise Precise
        {
            get;
        }
    }
}
