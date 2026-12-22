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
    [EnumCssTarget(HtmlTag.Div)]
    [EnumCssGroup]
    [GuidAttribute("bad37403-66da-49be-aabf-02338ba2578c")] //0374d3bada66be49aabf02338ba2578c
    public enum AlertCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert")]
        Alert,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-primary")]
        AlertPrimary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-secondary")]
        AlertSecondary,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-success")]
        AlertSuccess,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-danger")]
        AlertDanger,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-warning")]
        AlertWarning,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-info")]
        AlertInfo,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-light")]
        AlertLight,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-dark")]
        AlertDark,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-dismissible")]
        AlertDismissible,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssTarget(HtmlTag.H2)]
        [EnumCssTarget(HtmlTag.H3)]
        [EnumCssTarget(HtmlTag.H4)]
        [EnumCssTarget(HtmlTag.H5)]
        [EnumCssTarget(HtmlTag.H6)]
        [EnumCssName(EnumCssType.Inbuilt, "alert-heading")]
        AlertHeading,
        /// <summary>
        /// 警告框链接
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "alert-link")]
        AlertLink
    }
}
