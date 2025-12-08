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
    [HtmlTag(HtmlTag.Mark)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b1d77403-fee8-48ba-87c2-5d2261ca586b")] //0374d7b1e8feba4887c25d2261ca586b
    public sealed class HtmlMark : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlMark()
            : base(HtmlTag.Mark)
        {
        }
    }
}
