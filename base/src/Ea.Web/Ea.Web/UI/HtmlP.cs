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
    [HtmlTag(HtmlTag.P)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b2d77403-3c79-4173-8e45-25f270ba3f7e")] //0374d7b2793c73418e4525f270ba3f7e
    public sealed class HtmlP : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlP()
            : base(HtmlTag.P)
        {
        }
    }
}
