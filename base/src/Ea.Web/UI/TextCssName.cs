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
    /// 
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("c1d77403-64a9-4131-8060-630d67809a0b")] //0374d7c1a96431418060630d67809a0b
    public enum TextCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "attribute")]
        Attribute,
        /// <summary>
        /// 大段引用
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "blockquote")]
        Blockquote,
        /// <summary>
        /// 大段引用脚部
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "blockquote-footer")]
        BlockquoteFooter,
        /// <summary>
        /// 缩略词
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "initialism")]
        Initialism,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "mark")]
        Mark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "small")]
        Small,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-start")]
        TextStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-center")]
        TextCenter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-end")]
        TextEnd,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-sm-start")]
        TextSmStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-sm-center")]
        TextSmCenter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-sm-end")]
        TextSmEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-md-start")]
        TextMdStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-md-center")]
        TextMdCenter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-md-end")]
        TextMdEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-lg-start")]
        TextLgStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-lg-center")]
        TextLgCenter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-lg-end")]
        TextLgEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-xl-start")]
        TextXlStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-xl-center")]
        TextXlCenter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-xl-end")]
        TextXlEnd,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-wrap")]
        TextWrap,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-nowrap")]
        TextNowrap,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-truncate")]
        TextTruncate,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-break")]
        TextBreak,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-lowercase")]
        TextLowercase,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-uppercase")]
        TextUppercase,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-capitalize")]
        TextCapitalize,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fs-1")]
        FontSize1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fs-2")]
        FontSize2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fs-3")]
        FontSize3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fs-4")]
        FontSize4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fs-5")]
        FontSize5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fs-6")]
        FontSize6,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fw-bold")]
        FontWeightBold,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fw-bolder")]
        FontWeightBolder,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fw-normal")]
        FontWeightNormal,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fw-light")]
        FontWeightLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fw-lighter")]
        FontWeightLighter,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fst-italic")]
        FontItalic,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fst-normal")]
        FontNormal,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "lh-1")]
        LineHeight1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "lh-sm")]
        LineHeightSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "lh-base")]
        LineHeightBase,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "lh-lg")]
        LineHeightLg,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "font-monospace")]
        FontMonospace,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-reset")]
        TextReset,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-decoration-underline")]
        TextDecorationUnderline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-decoration-line-through")]
        TextDecorationLineThrought,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-decoration-none")]
        TextDecorationNone,
        /// <summary>
        /// 文本对齐-居中（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-xxl-center")]
        TextXxlCenter,
        /// <summary>
        /// 文本对齐-结束（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-xxl-end")]
        TextXxlEnd,
        /// <summary>
        /// 文本对齐-起始（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "text-xxl-start")]
        TextXxlStart
    }
}
