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
    [GuidAttribute("b9d77403-ec1b-403b-ba4e-5e864123515f")] //0374d7b91bec3b40ba4e5e864123515f
    public enum MediaCssName
    {
        /// <summary>
        /// 图文框
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssName(EnumCssType.Inbuilt, "media")]
        Media,
        /// <summary>
        /// 图文框正文（标题用h5）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "media-body")]
        MediaBody
    }
}
