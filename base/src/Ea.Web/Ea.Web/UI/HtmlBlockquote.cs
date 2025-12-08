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
    [HtmlTag(HtmlTag.Blockquote)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("acd77403-2845-46f1-bb0c-a2b68605cca5")] //0374d7ac4528f146bb0ca2b68605cca5
    public sealed class HtmlBlockquote : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlBlockquote()
            : base( HtmlTag.Blockquote )
        {
        }
    }
}
