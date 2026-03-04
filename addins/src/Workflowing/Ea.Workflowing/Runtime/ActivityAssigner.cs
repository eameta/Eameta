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
    [GuidAttribute("7b367e03-bf66-429b-a01e-62959b6c5d39")] //037e367b66bf9b42a01e62959b6c5d39
    public sealed class ActivityAssigner : ActivityWorkItem
    {
        /// <summary>
        /// 
        /// </summary>
        public override ActivityWorkItemType Type => ActivityWorkItemType.Assigner;
    }
}
