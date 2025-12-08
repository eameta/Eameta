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
    [EnumCssTarget(HtmlTag.Iframe)]
    [EnumCssTarget(HtmlTag.Embed)]
    [EnumCssTarget(HtmlTag.Object)]
    [EnumCssTarget(HtmlTag.Video)]
    [GuidAttribute("a4d77403-d79a-4d3b-a97f-993223b80e4c")] //0374d7a49ad73b4da97f993223b80e4c
    public enum EmbedCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "embed-responsive-item")]
        EmbedResponsiveItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "embed-responsive-21by9")]
        EmbedResponsive21by9,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "embed-responsive-16by9")]
        EmbedResponsive16by9,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "embed-responsive-4by3")]
        EmbedResponsive4by3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "embed-responsive-1by1")]
        EmbedResponsive1by1
    }
}
