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
    [GuidAttribute("003d6d03-ac7b-40fe-9f85-ec3c11a17a3a")] //036d3d007bacfe409f85ec3c11a17a3a
    public enum HtmlFigureCssName
    {
        /// <summary>
        /// 图示
        /// </summary>
        [EnumCssTarget(HtmlTag.Figure)]
        [EnumCssName(EnumCssType.Inbuilt, "figure")]
        Figure,
        /// <summary>
        /// 图示图片
        /// </summary>
        [EnumCssTarget(HtmlTag.Img)]
        [EnumCssName(EnumCssType.Inbuilt, "figure-img")]
        FigureImg,
        /// <summary>
        /// 图示标题
        /// </summary>
        [EnumCssTarget(HtmlTag.Figcaption)]
        [EnumCssName(EnumCssType.Inbuilt, "figure-caption")]
        FigureCaption
    }
}
