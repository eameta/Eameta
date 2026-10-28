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
    [EnumCssTarget(HtmlTag.Div)]
    [EnumCssTarget(HtmlTag.Fieldset)]
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("a6d77403-1004-4e7d-92f6-6758af87fb2e")] //0374d7a604107d4e92f66758af87fb2e
    public enum FlexCssName
    {
        /// <summary>
        /// 垂直顶对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-start")]
        AlignItemsStart,
        /// <summary>
        /// 垂直中对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-center")]
        AlignItemsCenter,
        /// <summary>
        /// 垂直对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-end")]
        AlignItemsEnd,
        /// <summary>
        /// 基线对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-basline")]
        AlignItemsBaseline,
        /// <summary>
        /// 拉伸对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-stretch")]
        AlignItemsStretch,

        /// <summary>
        /// 拉伸对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-md-stretch")]
        AlignItemsMdStretch,

        /// <summary>
        /// 本列垂直顶对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-start")]
        AlignSelfStart,
        /// <summary>
        /// 本列垂直中对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-center")]
        AlignSelfCenter,
        /// <summary>
        /// 本列垂直底对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-end")]
        AlignSelfEnd,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-row")]
        FlexRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-row-reverse")]
        FlexRowReverse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-column")]
        FlexColumn,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-column-reverse")]
        FlexColumnReverse,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-row")]
        FlexSmRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-row-reverse")]
        FlexSmRowReverse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-column")]
        FlexSmColumn,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-column-reverse")]
        FlexSmColumnReverse,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-row")]
        FlexMdRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-row-reverse")]
        FlexMdRowReverse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-column")]
        FlexMdColumn,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-column-reverse")]
        FlexMdColumnReverse,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-row")]
        FlexLgRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-row-reverse")]
        FlexLgRowReverse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-column")]
        FlexLgColumn,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-column-reverse")]
        FlexLgColumnReverse,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-row")]
        FlexXlRow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-row-reverse")]
        FlexXlRowReverse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-column")]
        FlexXlColumn,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-column-reverse")]
        FlexXlColumnReverse,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-grow-0")]
        FlexGrow0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-grow-1")]
        FlexGrow1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-shrink-0")]
        FlexShrink0,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-shrink-1")]
        FlexShrink1,


        /// <summary>
        /// 水平居前对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-start")]
        JustifyContentStart,
        /// <summary>
        /// 水平居中对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-center")]
        JustifyContentCenter,
        /// <summary>
        /// 水平居后对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-end")]
        JustifyContentEnd,
        /// <summary>
        /// 水平均分对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-around")]
        JustifyContentAround,
        /// <summary>
        /// 水平两端对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-between")]
        JustifyContentBetween
    }
}
