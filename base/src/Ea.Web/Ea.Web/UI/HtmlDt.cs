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
    [SpecialParent(typeof(HtmlDl), false)]
    [HtmlTag(HtmlTag.Dt)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("49ca7603-d631-492b-8dcd-fc7a715d2718")] //0376ca4931d62b498dcdfc7a715d2718
    public sealed class HtmlDt : AbstractHtmlDlChild
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlDt()
            : base( HtmlTag.Dt )
        {
        }
    }
}
