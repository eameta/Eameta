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
    [HtmlTag("header")]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("36207d03-ce9d-4b59-958d-331c718411aa")] //037d20369dce594b958d331c718411aa
    public sealed class HtmlHeader : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlHeader()
            : base( HtmlTag.Header )
        {
        }
    }
}
