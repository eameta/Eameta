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
    [GuidAttribute("7dd68203-ba75-4e86-b01c-2daefcd7637e")] //0382d67d75ba864eb01c2daefcd7637e
    public sealed class SingleRequestParameter : RequestParameter<Single>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return SingleType.Default; }
        }
    }
}
