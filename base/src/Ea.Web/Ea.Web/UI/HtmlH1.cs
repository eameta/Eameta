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
    [HtmlTag(HtmlTag.H1)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Basic))]
    [GuidAttribute("afd77403-2d5e-4433-9718-6bb52e76f0e4")] //0374d7af5e2d334497186bb52e76f0e4
    public sealed class HtmlH1 : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlH1()
            : base( HtmlTag.H1 )
        {
        }
    }
}
