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
    [GuidAttribute("a3c19503-3317-41fa-885b-38d47eb18d46")] //0395c1a31733fa41885b38d47eb18d46
    public sealed class DataKeyRequestParameter : RequestParameter<DataKey>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return DataKeyType.Default; }
        }
    }
}
