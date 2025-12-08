using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    ///  Indicators and unread counts
    /// </summary>
    [EnumCssTarget(HtmlTag.Span)]
    [EnumCssTarget(HtmlTag.A)]
    [EnumCssGroup]
    [GuidAttribute("c8d37403-5d86-44db-abac-66ee8e5e0f4c")] //0374d3c8865ddb44abac66ee8e5e0f4c
    public enum BadgeCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "badge")]
        Badge
    }
}
