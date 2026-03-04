using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Participants
{
    /// <summary>
    /// 运行时指定
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("10807c03-17f8-41ae-82ab-4594dcc85f8a")] //037c8010f817ae4182ab4594dcc85f8a
    public sealed class RuntimeDeputeParticipant : ManualActivityParticipant
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(int.MaxValue)]
        public int UpperLimit
        {
            get;
            set;
        } = int.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(1)]
        public int LowerLimit
        {
            get;
            set;
        } = 1;
    }
}
