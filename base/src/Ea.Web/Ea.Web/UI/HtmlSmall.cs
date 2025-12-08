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
    [Children]
    [HtmlTag(HtmlTag.Small)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b2d77403-91e3-497e-bb22-80920609cfc6")] //0374d7b2e3917e49bb2280920609cfc6
    public sealed class HtmlSmall : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlSmall()
            : base(HtmlTag.Small)
        {
        }
    }
}
