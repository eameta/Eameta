using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a1d77403-1d5e-4802-854a-2abd57059c8a")] //0374d7a15e1d0248854a2abd57059c8a
    public sealed class UnauthorizedResponderExtension : WebFormResponderExtension
    {
        /// <summary>
        /// 是否启用（默认不启用）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Enable
        {
            get;
            set;
        }
    }
}
