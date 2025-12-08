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
    [HtmlTag(HtmlTag.Section)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("a1d86e03-ce8d-4ccc-9f24-8cb37ad7e451")] //036ed8a18dcecc4c9f248cb37ad7e451
    public sealed class HtmlSection : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlSection()
            : base( HtmlTag.Section )
        {
        }
    }
}
