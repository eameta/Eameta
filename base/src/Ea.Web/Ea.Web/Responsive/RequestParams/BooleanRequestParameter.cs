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
    [GuidAttribute("0dd48203-17d0-43f4-a829-27b781f659ce")] //0382d40dd017f443a82927b781f659ce
    public sealed class BooleanRequestParameter : RequestParameter<Boolean>
    {
        /// <summary>
        /// 
        /// </summary>
        public override DataType DataType
        {
            get { return BooleanType.Default; }
        }
    }
}
