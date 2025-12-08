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
    [HtmlTag(HtmlTag.B)]
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("acd77403-2603-428a-a021-cb7ff16a3b06")] //0374d7ac03268a42a021cb7ff16a3b06
    public sealed class HtmlB : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlB()
            : base( HtmlTag.B )
        {
        }
    }
}
