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
    [HtmlTag(HtmlTag.H4)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("afd77403-8aec-4aff-8fa9-d1b03f2884ec")] //0374d7afec8aff4a8fa9d1b03f2884ec
    public sealed class HtmlH4 : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlH4()
            : base( HtmlTag.H4 )
        {
        }
    }
}
