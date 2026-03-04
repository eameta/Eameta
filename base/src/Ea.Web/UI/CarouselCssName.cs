using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 轮播
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("b1d86e03-30b3-4a32-8867-0567a7084c81")] //036ed8b1b330324a88670567a7084c81
    public enum CarouselCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel")]
        Carousel,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "slide")]
        Slide,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-indicators")]
        CarouselIndicators,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-inner")]
        CarouselInner,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-item")]
        CarouselItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-caption")]
        CarouselCaption,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-control-prev")]
        CarouselControlPrev,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-control-prev-icon")]
        CarouselControlPrevIcon,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-control-next")]
        CarouselControlNext,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "carousel-control-next-icon")]
        CarouselControlNextIcon
    }
}
