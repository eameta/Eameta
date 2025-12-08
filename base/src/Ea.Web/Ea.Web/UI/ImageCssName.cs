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
    [EnumCssTarget(HtmlTag.Img)]
    [EnumCssGroup]
    [GuidAttribute("b4d77403-2d3b-487d-ba12-968f83c88f3b")] //0374d7b43b2d7d48ba12968f83c88f3b
    public enum ImageCssName
    {
        /// <summary>
        /// 缩略图
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "img-thumbnail")]
        ImgThumbnail,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "img-fluid")]
        ImgFluid
    }
}
