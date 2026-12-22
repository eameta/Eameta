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
    [GuidAttribute("5a7c8203-78cc-420d-9aa1-d52aee4dba45")] //03827c5acc780d429aa1d52aee4dba45
    public enum OffcanvasCssName
    {
        /// <summary>
        /// 侧拉（首层）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas")]
        Offcanvas,
        /// <summary>
        /// 侧拉（顶部拉出）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-top")]
        OffcanvasTop,
        /// <summary>
        /// 侧拉（右边拉出）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-end")]
        OffcanvasEnd,
        /// <summary>
        /// 侧拉（底部拉出）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-bottom")]
        OffcanvasBottom,
        /// <summary>
        /// 侧拉（左边拉出）
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-start")]
        OffcanvasStart,
        /// <summary>
        /// 侧拉头部
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-header")]
        OffcanvasHeader,
        /// <summary>
        /// 侧拉标题
        /// </summary>
        [EnumCssTarget(HtmlTag.H1)]
        [EnumCssTarget(HtmlTag.H2)]
        [EnumCssTarget(HtmlTag.H3)]
        [EnumCssTarget(HtmlTag.H4)]
        [EnumCssTarget(HtmlTag.H5)]
        [EnumCssTarget(HtmlTag.H6)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-title")]
        OffcanvasTitle,
        /// <summary>
        /// 模态窗对话框头部
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-body")]
        OffcanvasBody,
        /// <summary>
        /// 隐藏中
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "hiding")]
        Hiding,
        /// <summary>
        /// 抽屉背景遮罩
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-backdrop")]
        OffcanvasBackdrop,
        /// <summary>
        /// 抽屉（lg）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-lg")]
        OffcanvasLg,
        /// <summary>
        /// 抽屉（md）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-md")]
        OffcanvasMd,
        /// <summary>
        /// 抽屉（sm）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-sm")]
        OffcanvasSm,
        /// <summary>
        /// 抽屉（xl）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-xl")]
        OffcanvasXl,
        /// <summary>
        /// 抽屉（xxl）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "offcanvas-xxl")]
        OffcanvasXxl,
        /// <summary>
        /// 显示中
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "showing")]
        Showing
    }
}
