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
    [HtmlTag(HtmlTag.Code)]
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("acd77403-54a3-4964-a887-79c5b031f324")] //0374d7aca3546449a88779c5b031f324
    public sealed class HtmlCode : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlCode()
            : base( HtmlTag.Code )
        {
        }
    }
}
