// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
        CarouselControlNextIcon,
        /// <summary>
        /// 深色走马灯
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "carousel-dark")]
        CarouselDark,
        /// <summary>
        /// 淡入淡出走马灯
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "carousel-fade")]
        CarouselFade,
        /// <summary>
        /// 走马灯项-过渡结束
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "carousel-item-end")]
        CarouselItemEnd,
        /// <summary>
        /// 走马灯项-下一个
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "carousel-item-next")]
        CarouselItemNext,
        /// <summary>
        /// 走马灯项-上一个
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "carousel-item-prev")]
        CarouselItemPrev,
        /// <summary>
        /// 走马灯项-过渡开始
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "carousel-item-start")]
        CarouselItemStart
    }
}
