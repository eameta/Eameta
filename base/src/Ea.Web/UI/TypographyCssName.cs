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
    [GuidAttribute("b3d77403-06da-40b0-8503-0462b1dd9cd6")] //0374d7b3da06b04085030462b1dd9cd6
    public enum TypographyCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssName(EnumCssType.Inbuilt, "display-1")]
        Display1,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssName(EnumCssType.Inbuilt, "display-2")]
        Display2,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssName(EnumCssType.Inbuilt, "display-3")]
        Display3,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssName(EnumCssType.Inbuilt, "display-4")]
        Display4,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssName(EnumCssType.Inbuilt, "display-5")]
        Display5,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssName(EnumCssType.Inbuilt, "display-6")]
        Display6,

        /// <summary>
        /// 导语
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "lead")]
        Lead,


        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Inbuilt, "list-inline")]
        ListInline,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Inbuilt, "list-unstyled")]
        ListUnstyled,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssName(EnumCssType.Inbuilt, "list-inline-item")]
        ListInlineItem,
        /// <summary>
        /// 逗号分隔
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Meta, "036c8824ff07eb4f8adbbb807b81530f")]
        ListEndWithComma,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssName(EnumCssType.Meta, "036c882661846946803b77b0a2e71a78")]
        ListSortable,
        /// <summary>
        /// 字重-中等
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fw-medium")]
        FwMedium,
        /// <summary>
        /// 字重-半粗
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "fw-semibold")]
        FwSemibold
    }
}
