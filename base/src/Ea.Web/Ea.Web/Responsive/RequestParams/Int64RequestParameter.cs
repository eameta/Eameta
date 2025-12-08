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
    [GuidAttribute("7ed68203-f5c3-426c-a251-a7c37451cd59")] //0382d67ec3f56c42a251a7c37451cd59
    public sealed class Int64RequestParameter : RequestParameter<Int64>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return Int64Type.Default; }
        }
    }
}
