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
    [HtmlTag(HtmlTag.H3)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("afd77403-38b5-4a2a-b6a3-4a66f3b77cd2")] //0374d7afb5382a4ab6a34a66f3b77cd2
    public sealed class HtmlH3 : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlH3()
            : base( HtmlTag.H3 )
        {
        }
    }
}
