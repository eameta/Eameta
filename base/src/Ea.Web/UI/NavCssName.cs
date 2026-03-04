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
    [GuidAttribute("b9d77403-bd8b-410f-aadc-dd7bf510acfa")] //0374d7b98bbd0f41aadcdd7bf510acfa
    public enum NavCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav")]
        Nav,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-pills")]
        NavPills,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-fill")]
        NavFill,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-justified")]
        NavJustified,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-item")]
        NavItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-link")]
        NavLink
    }
}
