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
    [GuidAttribute("b9d77403-7f6b-4e52-8b87-9c6062c04b22")] //0374d7b96b7f524e8b879c6062c04b22
    public enum NavbarCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar")]
        Navbar,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-light")]
        NavbarLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-dark")]
        NavbarDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-expand-sm")]
        NavbarExpandSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-expand-md")]
        NavbarExpandMd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-expand-lg")]
        NavbarExpandLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-expand-xl")]
        NavbarExpandXl,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.A)]
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-brand")]
        NavbarBrand,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-collapse")]
        NavbarCollapse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Button)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-toggler")]
        NavbarToggler,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-toggler-icon")]
        NavbarTogglerIcon,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-toggler-box")]
        NavbarTogglerBox,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-toggler-box-inner")]
        NavbarTogglerBoxInner,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Ul)]
        [EnumCssTarget(HtmlTag.Ol)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-nav")]
        NavbarNav,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "navbar-text")]
        NavbarText,
        /// <summary>
        /// MdiController页的顶导航条
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssTarget(HtmlTag.Nav)]
        [EnumCssTarget(HtmlTag.Header)]
        [EnumCssName(EnumCssType.Meta, "037f80bbdb806c41bf14bd88f7790399", FixedName = "navbar-mdicontroller")]
        NavbarMdiController,
        /// <summary>
        /// 导航栏展开
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "navbar-expand")]
        NavbarExpand,
        /// <summary>
        /// 导航栏展开（xxl）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "navbar-expand-xxl")]
        NavbarExpandXxl,
        /// <summary>
        /// 导航栏菜单可滚动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "navbar-nav-scroll")]
        NavbarNavScroll
    }
}
