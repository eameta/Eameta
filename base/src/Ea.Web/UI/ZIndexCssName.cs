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
    /// 层级
    /// </summary>
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("6af6fbaf-f5d6-5ae3-8163-1c72f1c2cf99")] //affbf66ad6f5e35a81631c72f1c2cf99
    public enum ZIndexCssName
    {
        /// <summary>
        /// 层级 0
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "z-0")]
        Z0,
        /// <summary>
        /// 层级 1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "z-1")]
        Z1,
        /// <summary>
        /// 层级 2
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "z-2")]
        Z2,
        /// <summary>
        /// 层级 3
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "z-3")]
        Z3,
        /// <summary>
        /// 层级 -1
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "z-n1")]
        ZN1
    }
}
