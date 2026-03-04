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
    [HtmlTag(HtmlTag.Figure)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("aed77403-0ea3-4d48-9533-7876ecf72dc9")] //0374d7aea30e484d95337876ecf72dc9
    public sealed class HtmlFigure : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlFigure()
            : base(HtmlTag.Figure)
        {
        }
    }
}
