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
    /// 气泡提示
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("77b0cd9b-c8ee-5869-b543-6f029410a693")] //9bcdb077eec86958b5436f029410a693
    public enum TooltipCssName
    {
        /// <summary>
        /// 气泡提示定位-自动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-tooltip-auto")]
        BsTooltipAuto,
        /// <summary>
        /// 气泡提示定位-下
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-tooltip-bottom")]
        BsTooltipBottom,
        /// <summary>
        /// 气泡提示定位-结束
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-tooltip-end")]
        BsTooltipEnd,
        /// <summary>
        /// 气泡提示定位-开始
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-tooltip-start")]
        BsTooltipStart,
        /// <summary>
        /// 气泡提示定位-上
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-tooltip-top")]
        BsTooltipTop,
        /// <summary>
        /// 气泡提示
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "tooltip")]
        Tooltip,
        /// <summary>
        /// 气泡提示箭头
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "tooltip-arrow")]
        TooltipArrow,
        /// <summary>
        /// 气泡提示内容
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "tooltip-inner")]
        TooltipInner
    }
}
