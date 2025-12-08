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
    [HtmlTag(HtmlTag.Figcaption)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("aed77403-cd80-45d7-ad09-0b96de4bc8df")] //0374d7ae80cdd745ad090b96de4bc8df
    public sealed class HtmlFigcaption : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlFigcaption()
            : base(HtmlTag.Figcaption)
        {
        }
    }
}
