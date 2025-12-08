using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Child)]
    [XmlSerializable]
    [GuidAttribute("d7d57403-0c20-4a0d-beba-7e9af83747f3")] //0374d5d7200c0d4abeba7e9af83747f3
    public sealed class ChildBfield: AbstractChildBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public override Grid12Colspan DefaultWidth
        {
            get { return Grid12Colspan.Full; }
        }
    }
}
