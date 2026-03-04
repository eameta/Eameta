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
    [Children]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Pre)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b2d77403-0196-47ee-88ab-644c28331c44")] //0374d7b29601ee4788ab644c28331c44
    public sealed class HtmlPre : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlPre()
            : base( HtmlTag.Pre )
        {
        }
    }
}
