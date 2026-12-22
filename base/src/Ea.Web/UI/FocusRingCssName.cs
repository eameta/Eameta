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
using System.Runtime.InteropServices;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 焦点环
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("0d9d3eb4-9b98-536a-9afd-faf2610a7089")] //b43e9d0d989b6a539afdfaf2610a7089
    public enum FocusRingCssName
    {
        /// <summary>
        /// 焦点环
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring")]
        FocusRing,
        /// <summary>
        /// 焦点环-危险
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-danger")]
        FocusRingDanger,
        /// <summary>
        /// 焦点环-暗色
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-dark")]
        FocusRingDark,
        /// <summary>
        /// 焦点环-信息
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-info")]
        FocusRingInfo,
        /// <summary>
        /// 焦点环-亮色
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-light")]
        FocusRingLight,
        /// <summary>
        /// 焦点环-主要
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-primary")]
        FocusRingPrimary,
        /// <summary>
        /// 焦点环-次要
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-secondary")]
        FocusRingSecondary,
        /// <summary>
        /// 焦点环-成功
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-success")]
        FocusRingSuccess,
        /// <summary>
        /// 焦点环-警告
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "focus-ring-warning")]
        FocusRingWarning
    }
}
