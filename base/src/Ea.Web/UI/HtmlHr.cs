using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Hr)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b0d77403-0e52-499c-a92e-8fba74d5569b")] //0374d7b0520e9c49a92e8fba74d5569b
    public sealed class HtmlHr: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlHr()
            : base(HtmlTag.Hr)
        {
        }
    }
}
