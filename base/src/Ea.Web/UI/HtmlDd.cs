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
    [GuidAttribute("4aca7603-a75a-4ab1-b130-24de4a870a13")] //0376ca4a5aa7b14ab13024de4a870a13
    public sealed class HtmlDd : AbstractHtmlDlChild
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlDd()
            : base( HtmlTag.Dd )
        {
        }
    }
}
