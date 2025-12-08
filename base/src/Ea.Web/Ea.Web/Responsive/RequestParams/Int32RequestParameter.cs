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
    [GuidAttribute("ad206f03-b177-4353-88f4-5d0585155619")] //036f20ad77b1534388f45d0585155619
    public sealed class Int32RequestParameter : RequestParameter<Int32>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return Int32Type.Default; }
        }
    }
}
