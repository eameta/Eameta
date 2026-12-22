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
    [GuidAttribute("b6d77403-2ae2-4893-825d-95c17896e354")] //0374d7b6e22a9348825d95c17896e354
    public enum ListGroupCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group")]
        ListGroup,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-flush")]
        ListGroupFlush,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item")]
        ListGroupItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-action")]
        ListGroupItemAction,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-primary")]
        ListGroupItemPrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-secondary")]
        ListGroupItemSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-success")]
        ListGroupItemSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-danger")]
        ListGroupItemDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-warning")]
        ListGroupItemWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-info")]
        ListGroupItemInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-light")]
        ListGroupItemLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "list-group-item-dark")]
        ListGroupItemDark,
        /// <summary>
        /// 水平列表组
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "list-group-horizontal")]
        ListGroupHorizontal,
        /// <summary>
        /// 水平列表组（lg 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "list-group-horizontal-lg")]
        ListGroupHorizontalLg,
        /// <summary>
        /// 水平列表组（md 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "list-group-horizontal-md")]
        ListGroupHorizontalMd,
        /// <summary>
        /// 水平列表组（sm 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "list-group-horizontal-sm")]
        ListGroupHorizontalSm,
        /// <summary>
        /// 水平列表组（xl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "list-group-horizontal-xl")]
        ListGroupHorizontalXl,
        /// <summary>
        /// 水平列表组（xxl 及以上）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "list-group-horizontal-xxl")]
        ListGroupHorizontalXxl,
        /// <summary>
        /// 带编号列表组
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "list-group-numbered")]
        ListGroupNumbered
    }
}
