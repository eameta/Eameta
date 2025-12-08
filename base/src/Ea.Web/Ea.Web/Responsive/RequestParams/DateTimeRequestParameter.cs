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
    [GuidAttribute("f2d38203-a715-4dd3-a939-8608a4c652ff")] //0382d3f215a7d34da9398608a4c652ff
    public sealed class DateTimeRequestParameter : RequestParameter<DateTime>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return DateTimeType.Default; }
        }
    }
}
