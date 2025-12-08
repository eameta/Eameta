using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页面加载相关
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("e9338303-d00c-4d62-940e-dcf93e67d0e5")] //038333e90cd0624d940edcf93e67d0e5
    public enum PageLoadingCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Meta, "038333ee4fd65146b507d519d14a1fca", FixedName = "ea-loading")]
        Loading
    }
}