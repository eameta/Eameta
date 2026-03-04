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
    [Children(typeof(AbstractHtmlDlChild), true)]
    [HtmlTag(HtmlTag.Dl)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("45ca7603-1fd5-48d5-9d2a-80b8215a858f")] //0376ca45d51fd5489d2a80b8215a858f
    public sealed class HtmlDl : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlDl()
            : base( HtmlTag.Dl )
        {
        }
    }
}
