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
    /// 占位符
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("df30e945-e0b7-5d13-9cbc-b7eca1cf1f7c")] //45e930dfb7e0135d9cbcb7eca1cf1f7c
    public enum PlaceholderCssName
    {
        /// <summary>
        /// 占位符
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "placeholder")]
        Placeholder,
        /// <summary>
        /// 占位符微光
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "placeholder-glow")]
        PlaceholderGlow,
        /// <summary>
        /// 占位符（大）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "placeholder-lg")]
        PlaceholderLg,
        /// <summary>
        /// 占位符（小）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "placeholder-sm")]
        PlaceholderSm,
        /// <summary>
        /// 占位符波浪
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "placeholder-wave")]
        PlaceholderWave,
        /// <summary>
        /// 占位符（超小）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "placeholder-xs")]
        PlaceholderXs
    }
}
