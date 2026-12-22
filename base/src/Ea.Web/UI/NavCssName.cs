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
    [GuidAttribute("b9d77403-bd8b-410f-aadc-dd7bf510acfa")] //0374d7b98bbd0f41aadcdd7bf510acfa
    public enum NavCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav")]
        Nav,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-pills")]
        NavPills,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-fill")]
        NavFill,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-justified")]
        NavJustified,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Li)]
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-item")]
        NavItem,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssName(EnumCssType.Inbuilt, "nav-link")]
        NavLink,
        /// <summary>
        /// 选项卡导航
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "nav-tabs")]
        NavTabs,
        /// <summary>
        /// 下划线导航
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "nav-underline")]
        NavUnderline,
        /// <summary>
        /// 选项卡内容
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "tab-content")]
        TabContent,
        /// <summary>
        /// 选项卡面板
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "tab-pane")]
        TabPane
    }
}
