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
    /// 下拉菜单
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("a4d77403-6d6e-42c3-ab81-076757bdb53f")] //0374d7a46e6dc342ab81076757bdb53f
    public enum DropdownCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown")]
        Dropdown,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropup")]
        Dropup,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropend")]
        Dropend,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropstart")]
        Dropstart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-toggle")]
        DropdownToggle,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-toggle-split")]
        DropdownToggleSplit,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu")]
        DropdownMenu,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-dark")]
        DropdownMenuDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-start")]
        DropdownMenuStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-sm-start")]
        DropdownMenuSmStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-md-start")]
        DropdownMenuMdStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-lg-start")]
        DropdownMenuLgStart,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-xl-start")]
        DropdownMenuXlStart,

        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-end")]
        DropdownMenuEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-sm-end")]
        DropdownMenuSmEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-md-end")]
        DropdownMenuMdEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-lg-end")]
        DropdownMenuLgEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-xl-end")]
        DropdownMenuXlEnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-item")]
        DropdownItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-item-text")]
        DropdownItemText,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssTarget(HtmlTag.H2)]
        [EnumCssTarget(HtmlTag.H3)]
        [EnumCssTarget(HtmlTag.H4)]
        [EnumCssTarget(HtmlTag.H5)]
        [EnumCssTarget(HtmlTag.H6)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-header")]
        DropdownHeader,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-divider")]
        DropdownDivider,
        /// <summary>
        /// 下拉菜单居中
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-center")]
        DropdownCenter,
        /// <summary>
        /// 下拉菜单结束对齐（xxl）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-xxl-end")]
        DropdownMenuXxlEnd,
        /// <summary>
        /// 下拉菜单起始对齐（xxl）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "dropdown-menu-xxl-start")]
        DropdownMenuXxlStart,
        /// <summary>
        /// 上拉菜单居中
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "dropup-center")]
        DropupCenter
    }
}
