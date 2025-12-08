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
    [GuidAttribute("83d68203-cd83-4438-b29c-3e0f0be440a5")] //0382d68383cd3844b29c3e0f0be440a5
    public sealed class DoubleRequestParameter : RequestParameter<Double>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return DoubleType.Default; }
        }
    }
}
