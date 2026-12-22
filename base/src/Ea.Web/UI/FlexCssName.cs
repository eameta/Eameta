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
        [EnumCssName(EnumCssType.Inbuilt, "align-items-baseline")]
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
        JustifyContentBetween,
        /// <summary>
        /// 多行交叉轴对齐-环绕分布
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-around")]
        AlignContentAround,
        /// <summary>
        /// 多行交叉轴对齐-两端对齐
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-between")]
        AlignContentBetween,
        /// <summary>
        /// 多行交叉轴对齐-居中
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-center")]
        AlignContentCenter,
        /// <summary>
        /// 多行交叉轴对齐-结束
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-end")]
        AlignContentEnd,
        /// <summary>
        /// 多行交叉轴对齐-环绕分布（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-lg-around")]
        AlignContentLgAround,
        /// <summary>
        /// 多行交叉轴对齐-两端对齐（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-lg-between")]
        AlignContentLgBetween,
        /// <summary>
        /// 多行交叉轴对齐-居中（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-lg-center")]
        AlignContentLgCenter,
        /// <summary>
        /// 多行交叉轴对齐-结束（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-lg-end")]
        AlignContentLgEnd,
        /// <summary>
        /// 多行交叉轴对齐-起始（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-lg-start")]
        AlignContentLgStart,
        /// <summary>
        /// 多行交叉轴对齐-拉伸（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-lg-stretch")]
        AlignContentLgStretch,
        /// <summary>
        /// 多行交叉轴对齐-环绕分布（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-md-around")]
        AlignContentMdAround,
        /// <summary>
        /// 多行交叉轴对齐-两端对齐（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-md-between")]
        AlignContentMdBetween,
        /// <summary>
        /// 多行交叉轴对齐-居中（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-md-center")]
        AlignContentMdCenter,
        /// <summary>
        /// 多行交叉轴对齐-结束（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-md-end")]
        AlignContentMdEnd,
        /// <summary>
        /// 多行交叉轴对齐-起始（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-md-start")]
        AlignContentMdStart,
        /// <summary>
        /// 多行交叉轴对齐-拉伸（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-md-stretch")]
        AlignContentMdStretch,
        /// <summary>
        /// 多行交叉轴对齐-环绕分布（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-sm-around")]
        AlignContentSmAround,
        /// <summary>
        /// 多行交叉轴对齐-两端对齐（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-sm-between")]
        AlignContentSmBetween,
        /// <summary>
        /// 多行交叉轴对齐-居中（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-sm-center")]
        AlignContentSmCenter,
        /// <summary>
        /// 多行交叉轴对齐-结束（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-sm-end")]
        AlignContentSmEnd,
        /// <summary>
        /// 多行交叉轴对齐-起始（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-sm-start")]
        AlignContentSmStart,
        /// <summary>
        /// 多行交叉轴对齐-拉伸（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-sm-stretch")]
        AlignContentSmStretch,
        /// <summary>
        /// 多行交叉轴对齐-起始
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-start")]
        AlignContentStart,
        /// <summary>
        /// 多行交叉轴对齐-拉伸
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-stretch")]
        AlignContentStretch,
        /// <summary>
        /// 多行交叉轴对齐-环绕分布（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xl-around")]
        AlignContentXlAround,
        /// <summary>
        /// 多行交叉轴对齐-两端对齐（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xl-between")]
        AlignContentXlBetween,
        /// <summary>
        /// 多行交叉轴对齐-居中（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xl-center")]
        AlignContentXlCenter,
        /// <summary>
        /// 多行交叉轴对齐-结束（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xl-end")]
        AlignContentXlEnd,
        /// <summary>
        /// 多行交叉轴对齐-起始（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xl-start")]
        AlignContentXlStart,
        /// <summary>
        /// 多行交叉轴对齐-拉伸（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xl-stretch")]
        AlignContentXlStretch,
        /// <summary>
        /// 多行交叉轴对齐-环绕分布（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xxl-around")]
        AlignContentXxlAround,
        /// <summary>
        /// 多行交叉轴对齐-两端对齐（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xxl-between")]
        AlignContentXxlBetween,
        /// <summary>
        /// 多行交叉轴对齐-居中（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xxl-center")]
        AlignContentXxlCenter,
        /// <summary>
        /// 多行交叉轴对齐-结束（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xxl-end")]
        AlignContentXxlEnd,
        /// <summary>
        /// 多行交叉轴对齐-起始（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xxl-start")]
        AlignContentXxlStart,
        /// <summary>
        /// 多行交叉轴对齐-拉伸（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-content-xxl-stretch")]
        AlignContentXxlStretch,
        /// <summary>
        /// 交叉轴对齐-基线（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-lg-baseline")]
        AlignItemsLgBaseline,
        /// <summary>
        /// 交叉轴对齐-居中（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-lg-center")]
        AlignItemsLgCenter,
        /// <summary>
        /// 交叉轴对齐-结束（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-lg-end")]
        AlignItemsLgEnd,
        /// <summary>
        /// 交叉轴对齐-起始（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-lg-start")]
        AlignItemsLgStart,
        /// <summary>
        /// 交叉轴对齐-拉伸（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-lg-stretch")]
        AlignItemsLgStretch,
        /// <summary>
        /// 交叉轴对齐-基线（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-md-baseline")]
        AlignItemsMdBaseline,
        /// <summary>
        /// 交叉轴对齐-居中（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-md-center")]
        AlignItemsMdCenter,
        /// <summary>
        /// 交叉轴对齐-结束（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-md-end")]
        AlignItemsMdEnd,
        /// <summary>
        /// 交叉轴对齐-起始（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-md-start")]
        AlignItemsMdStart,
        /// <summary>
        /// 交叉轴对齐-基线（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-sm-baseline")]
        AlignItemsSmBaseline,
        /// <summary>
        /// 交叉轴对齐-居中（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-sm-center")]
        AlignItemsSmCenter,
        /// <summary>
        /// 交叉轴对齐-结束（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-sm-end")]
        AlignItemsSmEnd,
        /// <summary>
        /// 交叉轴对齐-起始（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-sm-start")]
        AlignItemsSmStart,
        /// <summary>
        /// 交叉轴对齐-拉伸（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-sm-stretch")]
        AlignItemsSmStretch,
        /// <summary>
        /// 交叉轴对齐-基线（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xl-baseline")]
        AlignItemsXlBaseline,
        /// <summary>
        /// 交叉轴对齐-居中（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xl-center")]
        AlignItemsXlCenter,
        /// <summary>
        /// 交叉轴对齐-结束（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xl-end")]
        AlignItemsXlEnd,
        /// <summary>
        /// 交叉轴对齐-起始（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xl-start")]
        AlignItemsXlStart,
        /// <summary>
        /// 交叉轴对齐-拉伸（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xl-stretch")]
        AlignItemsXlStretch,
        /// <summary>
        /// 交叉轴对齐-基线（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xxl-baseline")]
        AlignItemsXxlBaseline,
        /// <summary>
        /// 交叉轴对齐-居中（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xxl-center")]
        AlignItemsXxlCenter,
        /// <summary>
        /// 交叉轴对齐-结束（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xxl-end")]
        AlignItemsXxlEnd,
        /// <summary>
        /// 交叉轴对齐-起始（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xxl-start")]
        AlignItemsXxlStart,
        /// <summary>
        /// 交叉轴对齐-拉伸（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-items-xxl-stretch")]
        AlignItemsXxlStretch,
        /// <summary>
        /// 自身交叉轴对齐-自动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-auto")]
        AlignSelfAuto,
        /// <summary>
        /// 自身交叉轴对齐-基线
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-baseline")]
        AlignSelfBaseline,
        /// <summary>
        /// 自身交叉轴对齐-自动（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-lg-auto")]
        AlignSelfLgAuto,
        /// <summary>
        /// 自身交叉轴对齐-基线（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-lg-baseline")]
        AlignSelfLgBaseline,
        /// <summary>
        /// 自身交叉轴对齐-居中（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-lg-center")]
        AlignSelfLgCenter,
        /// <summary>
        /// 自身交叉轴对齐-结束（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-lg-end")]
        AlignSelfLgEnd,
        /// <summary>
        /// 自身交叉轴对齐-起始（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-lg-start")]
        AlignSelfLgStart,
        /// <summary>
        /// 自身交叉轴对齐-拉伸（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-lg-stretch")]
        AlignSelfLgStretch,
        /// <summary>
        /// 自身交叉轴对齐-自动（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-md-auto")]
        AlignSelfMdAuto,
        /// <summary>
        /// 自身交叉轴对齐-基线（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-md-baseline")]
        AlignSelfMdBaseline,
        /// <summary>
        /// 自身交叉轴对齐-居中（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-md-center")]
        AlignSelfMdCenter,
        /// <summary>
        /// 自身交叉轴对齐-结束（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-md-end")]
        AlignSelfMdEnd,
        /// <summary>
        /// 自身交叉轴对齐-起始（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-md-start")]
        AlignSelfMdStart,
        /// <summary>
        /// 自身交叉轴对齐-拉伸（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-md-stretch")]
        AlignSelfMdStretch,
        /// <summary>
        /// 自身交叉轴对齐-自动（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-sm-auto")]
        AlignSelfSmAuto,
        /// <summary>
        /// 自身交叉轴对齐-基线（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-sm-baseline")]
        AlignSelfSmBaseline,
        /// <summary>
        /// 自身交叉轴对齐-居中（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-sm-center")]
        AlignSelfSmCenter,
        /// <summary>
        /// 自身交叉轴对齐-结束（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-sm-end")]
        AlignSelfSmEnd,
        /// <summary>
        /// 自身交叉轴对齐-起始（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-sm-start")]
        AlignSelfSmStart,
        /// <summary>
        /// 自身交叉轴对齐-拉伸（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-sm-stretch")]
        AlignSelfSmStretch,
        /// <summary>
        /// 自身交叉轴对齐-拉伸
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-stretch")]
        AlignSelfStretch,
        /// <summary>
        /// 自身交叉轴对齐-自动（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xl-auto")]
        AlignSelfXlAuto,
        /// <summary>
        /// 自身交叉轴对齐-基线（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xl-baseline")]
        AlignSelfXlBaseline,
        /// <summary>
        /// 自身交叉轴对齐-居中（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xl-center")]
        AlignSelfXlCenter,
        /// <summary>
        /// 自身交叉轴对齐-结束（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xl-end")]
        AlignSelfXlEnd,
        /// <summary>
        /// 自身交叉轴对齐-起始（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xl-start")]
        AlignSelfXlStart,
        /// <summary>
        /// 自身交叉轴对齐-拉伸（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xl-stretch")]
        AlignSelfXlStretch,
        /// <summary>
        /// 自身交叉轴对齐-自动（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xxl-auto")]
        AlignSelfXxlAuto,
        /// <summary>
        /// 自身交叉轴对齐-基线（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xxl-baseline")]
        AlignSelfXxlBaseline,
        /// <summary>
        /// 自身交叉轴对齐-居中（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xxl-center")]
        AlignSelfXxlCenter,
        /// <summary>
        /// 自身交叉轴对齐-结束（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xxl-end")]
        AlignSelfXxlEnd,
        /// <summary>
        /// 自身交叉轴对齐-起始（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xxl-start")]
        AlignSelfXxlStart,
        /// <summary>
        /// 自身交叉轴对齐-拉伸（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "align-self-xxl-stretch")]
        AlignSelfXxlStretch,
        /// <summary>
        /// 弹性-自动填充
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-fill")]
        FlexFill,
        /// <summary>
        /// 弹性-自动填充（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-fill")]
        FlexLgFill,
        /// <summary>
        /// 弹性-禁止伸展（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-grow-0")]
        FlexLgGrow0,
        /// <summary>
        /// 弹性-允许伸展（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-grow-1")]
        FlexLgGrow1,
        /// <summary>
        /// 弹性-不换行（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-nowrap")]
        FlexLgNowrap,
        /// <summary>
        /// 弹性-禁止收缩（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-shrink-0")]
        FlexLgShrink0,
        /// <summary>
        /// 弹性-允许收缩（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-shrink-1")]
        FlexLgShrink1,
        /// <summary>
        /// 弹性-允许换行（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-wrap")]
        FlexLgWrap,
        /// <summary>
        /// 弹性-反向换行（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-lg-wrap-reverse")]
        FlexLgWrapReverse,
        /// <summary>
        /// 弹性-自动填充（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-fill")]
        FlexMdFill,
        /// <summary>
        /// 弹性-禁止伸展（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-grow-0")]
        FlexMdGrow0,
        /// <summary>
        /// 弹性-允许伸展（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-grow-1")]
        FlexMdGrow1,
        /// <summary>
        /// 弹性-不换行（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-nowrap")]
        FlexMdNowrap,
        /// <summary>
        /// 弹性-禁止收缩（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-shrink-0")]
        FlexMdShrink0,
        /// <summary>
        /// 弹性-允许收缩（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-shrink-1")]
        FlexMdShrink1,
        /// <summary>
        /// 弹性-允许换行（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-wrap")]
        FlexMdWrap,
        /// <summary>
        /// 弹性-反向换行（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-md-wrap-reverse")]
        FlexMdWrapReverse,
        /// <summary>
        /// 弹性-不换行
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-nowrap")]
        FlexNowrap,
        /// <summary>
        /// 弹性-自动填充（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-fill")]
        FlexSmFill,
        /// <summary>
        /// 弹性-禁止伸展（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-grow-0")]
        FlexSmGrow0,
        /// <summary>
        /// 弹性-允许伸展（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-grow-1")]
        FlexSmGrow1,
        /// <summary>
        /// 弹性-不换行（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-nowrap")]
        FlexSmNowrap,
        /// <summary>
        /// 弹性-禁止收缩（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-shrink-0")]
        FlexSmShrink0,
        /// <summary>
        /// 弹性-允许收缩（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-shrink-1")]
        FlexSmShrink1,
        /// <summary>
        /// 弹性-允许换行（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-wrap")]
        FlexSmWrap,
        /// <summary>
        /// 弹性-反向换行（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-sm-wrap-reverse")]
        FlexSmWrapReverse,
        /// <summary>
        /// 弹性-允许换行
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-wrap")]
        FlexWrap,
        /// <summary>
        /// 弹性-反向换行
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-wrap-reverse")]
        FlexWrapReverse,
        /// <summary>
        /// 弹性-自动填充（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-fill")]
        FlexXlFill,
        /// <summary>
        /// 弹性-禁止伸展（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-grow-0")]
        FlexXlGrow0,
        /// <summary>
        /// 弹性-允许伸展（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-grow-1")]
        FlexXlGrow1,
        /// <summary>
        /// 弹性-不换行（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-nowrap")]
        FlexXlNowrap,
        /// <summary>
        /// 弹性-禁止收缩（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-shrink-0")]
        FlexXlShrink0,
        /// <summary>
        /// 弹性-允许收缩（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-shrink-1")]
        FlexXlShrink1,
        /// <summary>
        /// 弹性-允许换行（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-wrap")]
        FlexXlWrap,
        /// <summary>
        /// 弹性-反向换行（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xl-wrap-reverse")]
        FlexXlWrapReverse,
        /// <summary>
        /// 弹性-纵向排列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-column")]
        FlexXxlColumn,
        /// <summary>
        /// 弹性-纵向反向排列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-column-reverse")]
        FlexXxlColumnReverse,
        /// <summary>
        /// 弹性-自动填充（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-fill")]
        FlexXxlFill,
        /// <summary>
        /// 弹性-禁止伸展（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-grow-0")]
        FlexXxlGrow0,
        /// <summary>
        /// 弹性-允许伸展（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-grow-1")]
        FlexXxlGrow1,
        /// <summary>
        /// 弹性-不换行（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-nowrap")]
        FlexXxlNowrap,
        /// <summary>
        /// 弹性-横向排列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-row")]
        FlexXxlRow,
        /// <summary>
        /// 弹性-横向反向排列（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-row-reverse")]
        FlexXxlRowReverse,
        /// <summary>
        /// 弹性-禁止收缩（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-shrink-0")]
        FlexXxlShrink0,
        /// <summary>
        /// 弹性-允许收缩（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-shrink-1")]
        FlexXxlShrink1,
        /// <summary>
        /// 弹性-允许换行（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-wrap")]
        FlexXxlWrap,
        /// <summary>
        /// 弹性-反向换行（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "flex-xxl-wrap-reverse")]
        FlexXxlWrapReverse,
        /// <summary>
        /// 主轴对齐-均匀分布
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-evenly")]
        JustifyContentEvenly,
        /// <summary>
        /// 主轴对齐-环绕分布（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-lg-around")]
        JustifyContentLgAround,
        /// <summary>
        /// 主轴对齐-两端对齐（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-lg-between")]
        JustifyContentLgBetween,
        /// <summary>
        /// 主轴对齐-居中（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-lg-center")]
        JustifyContentLgCenter,
        /// <summary>
        /// 主轴对齐-结束（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-lg-end")]
        JustifyContentLgEnd,
        /// <summary>
        /// 主轴对齐-均匀分布（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-lg-evenly")]
        JustifyContentLgEvenly,
        /// <summary>
        /// 主轴对齐-起始（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-lg-start")]
        JustifyContentLgStart,
        /// <summary>
        /// 主轴对齐-环绕分布（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-md-around")]
        JustifyContentMdAround,
        /// <summary>
        /// 主轴对齐-两端对齐（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-md-between")]
        JustifyContentMdBetween,
        /// <summary>
        /// 主轴对齐-居中（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-md-center")]
        JustifyContentMdCenter,
        /// <summary>
        /// 主轴对齐-结束（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-md-end")]
        JustifyContentMdEnd,
        /// <summary>
        /// 主轴对齐-均匀分布（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-md-evenly")]
        JustifyContentMdEvenly,
        /// <summary>
        /// 主轴对齐-起始（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-md-start")]
        JustifyContentMdStart,
        /// <summary>
        /// 主轴对齐-环绕分布（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-sm-around")]
        JustifyContentSmAround,
        /// <summary>
        /// 主轴对齐-两端对齐（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-sm-between")]
        JustifyContentSmBetween,
        /// <summary>
        /// 主轴对齐-居中（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-sm-center")]
        JustifyContentSmCenter,
        /// <summary>
        /// 主轴对齐-结束（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-sm-end")]
        JustifyContentSmEnd,
        /// <summary>
        /// 主轴对齐-均匀分布（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-sm-evenly")]
        JustifyContentSmEvenly,
        /// <summary>
        /// 主轴对齐-起始（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-sm-start")]
        JustifyContentSmStart,
        /// <summary>
        /// 主轴对齐-环绕分布（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xl-around")]
        JustifyContentXlAround,
        /// <summary>
        /// 主轴对齐-两端对齐（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xl-between")]
        JustifyContentXlBetween,
        /// <summary>
        /// 主轴对齐-居中（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xl-center")]
        JustifyContentXlCenter,
        /// <summary>
        /// 主轴对齐-结束（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xl-end")]
        JustifyContentXlEnd,
        /// <summary>
        /// 主轴对齐-均匀分布（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xl-evenly")]
        JustifyContentXlEvenly,
        /// <summary>
        /// 主轴对齐-起始（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xl-start")]
        JustifyContentXlStart,
        /// <summary>
        /// 主轴对齐-环绕分布（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xxl-around")]
        JustifyContentXxlAround,
        /// <summary>
        /// 主轴对齐-两端对齐（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xxl-between")]
        JustifyContentXxlBetween,
        /// <summary>
        /// 主轴对齐-居中（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xxl-center")]
        JustifyContentXxlCenter,
        /// <summary>
        /// 主轴对齐-结束（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xxl-end")]
        JustifyContentXxlEnd,
        /// <summary>
        /// 主轴对齐-均匀分布（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xxl-evenly")]
        JustifyContentXxlEvenly,
        /// <summary>
        /// 主轴对齐-起始（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "justify-content-xxl-start")]
        JustifyContentXxlStart
    }
}
