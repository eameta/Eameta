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
    [HtmlTag(HtmlTag.Strong)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("b3d77403-7f44-4674-8821-5de0afc8ecd6")] //0374d7b3447f744688215de0afc8ecd6
    public sealed class HtmlStrong : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlStrong()
            : base( HtmlTag.Strong )
        {
        }
    }
}
