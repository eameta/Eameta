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
    /// 弹出框
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("b2b2f6bd-c4b0-5706-9747-c9ac6fce93bb")] //bdf6b2b2b0c406579747c9ac6fce93bb
    public enum PopoverCssName
    {
        /// <summary>
        /// 弹出框定位-自动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-popover-auto")]
        BsPopoverAuto,
        /// <summary>
        /// 弹出框定位-下
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-popover-bottom")]
        BsPopoverBottom,
        /// <summary>
        /// 弹出框定位-结束
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-popover-end")]
        BsPopoverEnd,
        /// <summary>
        /// 弹出框定位-开始
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-popover-start")]
        BsPopoverStart,
        /// <summary>
        /// 弹出框定位-上
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "bs-popover-top")]
        BsPopoverTop,
        /// <summary>
        /// 弹出框
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "popover")]
        Popover,
        /// <summary>
        /// 弹出框箭头
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "popover-arrow")]
        PopoverArrow,
        /// <summary>
        /// 弹出框主体
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "popover-body")]
        PopoverBody,
        /// <summary>
        /// 弹出框头部
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "popover-header")]
        PopoverHeader
    }
}
