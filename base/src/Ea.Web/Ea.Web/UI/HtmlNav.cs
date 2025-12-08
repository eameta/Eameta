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
    [HtmlTag(HtmlTag.Nav)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b2d77403-161d-49cc-8791-2919b9e7ff2c")] //0374d7b21d16cc4987912919b9e7ff2c
    public sealed class HtmlNav : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlNav()
            : base(HtmlTag.Nav)
        {
        }
    }
}
