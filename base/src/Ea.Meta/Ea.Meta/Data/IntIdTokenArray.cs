using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e4f06c03-0e66-4951-9a20-7d71bc1fdd19")] //036cf0e4660e51499a207d71bc1fdd19
    public sealed class IntIdTokenArray: BatchDataArray<IntIdToken, int>
    {
        /// <summary>
        /// 
        /// </summary>
        public override IntIdToken[] Items
        {
            get { return base.Items; }
            set { base.Items = value; }
        }
    }
}
