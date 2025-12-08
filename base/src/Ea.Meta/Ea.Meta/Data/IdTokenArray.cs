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
    [GuidAttribute("985d9103-a2ab-47f8-9732-acf59a945e8f")] //03915d98aba2f8479732acf59a945e8f
    public sealed class IdTokenArray: BatchDataArray<IdToken, Comb>
    {
        /// <summary>
        /// 
        /// </summary>
        public override IdToken[] Items
        {
            get { return base.Items; }
            set { base.Items = value; }
        }
    }
}
