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
    [HtmlTag(HtmlTag.Main)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("a0d86e03-c190-457d-b3ce-27e909021156")] //036ed8a090c17d45b3ce27e909021156
    public sealed class HtmlMain : AbstractHtmlContainerElementControl, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlMain()
            : base( HtmlTag.Main )
        {
        }
    }
}
