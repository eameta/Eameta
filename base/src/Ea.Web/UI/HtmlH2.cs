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
    [HtmlTag(HtmlTag.H2)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("afd77403-0288-437f-b0b2-d8b07e203686")] //0374d7af88027f43b0b2d8b07e203686
    public sealed class HtmlH2 : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlH2()
            : base( HtmlTag.H2 )
        {
        }
    }
}
