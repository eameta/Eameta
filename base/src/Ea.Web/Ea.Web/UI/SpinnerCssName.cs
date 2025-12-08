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
    [GuidAttribute("310e7f03-b38a-4e97-98fd-8a1b178527c3")] //037f0e318ab3974e98fd8a1b178527c3
    public enum SpinnerCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "spinner-border")]
        SpinnerBorder,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "spinner-grow")]
        SpinnerGrow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "spinner-border-sm")]
        SpinnerBorderSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "spinner-grow-sm")]
        SpinnerGrowSm,

    }
}
