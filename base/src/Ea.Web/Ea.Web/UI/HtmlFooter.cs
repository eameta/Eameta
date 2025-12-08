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
    [HtmlTag("footer")]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("aed77403-26f2-4a9a-b600-fe91bc64d504")] //0374d7aef2269a4ab600fe91bc64d504
    public sealed class HtmlFooter : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlFooter()
            : base( HtmlTag.Footer )
        {
        }
    }
}
