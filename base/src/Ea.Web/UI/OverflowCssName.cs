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
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [EnumCssGroup]
    [GuidAttribute("b9646f03-4531-41cb-b7e9-95ec142797c2")] //036f64b93145cb41b7e995ec142797c2
    public enum OverflowCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-auto")]
        OverflowAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-hidden")]
        OverflowHidden,
        /// <summary>
        /// 溢出-滚动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-scroll")]
        OverflowScroll,
        /// <summary>
        /// 溢出-可见
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-visible")]
        OverflowVisible,
        /// <summary>
        /// 溢出-x-auto
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-x-auto")]
        OverflowXAuto,
        /// <summary>
        /// 溢出-x-hidden
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-x-hidden")]
        OverflowXHidden,
        /// <summary>
        /// 溢出-x-scroll
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-x-scroll")]
        OverflowXScroll,
        /// <summary>
        /// 溢出-x-visible
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-x-visible")]
        OverflowXVisible,
        /// <summary>
        /// 溢出-y-auto
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-y-auto")]
        OverflowYAuto,
        /// <summary>
        /// 溢出-y-hidden
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-y-hidden")]
        OverflowYHidden,
        /// <summary>
        /// 溢出-y-scroll
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-y-scroll")]
        OverflowYScroll,
        /// <summary>
        /// 溢出-y-visible
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-y-visible")]
        OverflowYVisible
    }
}
