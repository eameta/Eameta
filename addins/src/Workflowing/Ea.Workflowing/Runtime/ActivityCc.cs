using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3ff47d03-7cd4-4682-b05e-c0376f4805dc")] //037df43fd47c8246b05ec0376f4805dc
    public sealed class ActivityCc : ActivityWorkItem
    {
        /// <summary>
        /// 
        /// </summary>
        public override ActivityWorkItemType Type => ActivityWorkItemType.Cc;
    }
}
