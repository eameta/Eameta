using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("d2d57403-da1b-48dd-8737-6be0e1306957")] //0374d5d21bdadd4887376be0e1306957
    public enum BreadcrumbCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Inbuilt, "breadcrumb")]
        Breadcrumb,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssName(EnumCssType.Inbuilt, "breadcrumb-item")]
        BreadcrumbItem
    }
}
