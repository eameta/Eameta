using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Responsive.RequestParams
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("4d0c6f03-448f-4a33-b3b4-b06edbc4beab")] //036f0c4d8f44334ab3b4b06edbc4beab
    public sealed class CombRequestParameter : RequestParameter<Comb>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return CombType.Default; }
        }
    }
}
