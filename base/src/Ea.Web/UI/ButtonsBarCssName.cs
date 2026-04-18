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
    [EnumCssTarget(typeof(ButtonsBar))]
    [EnumCssGroup]
    [GuidAttribute("86e06f03-2aff-421f-81f8-2da170534484")] // 036fe086ff2a1f4281f82da170534484
    public enum ButtonsBarCssName
    {
        /// <summary>
        /// 基本样式
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036fe0873de3a34aab402e22befa58d9", FixedName = "ea-buttonsbar")] // 87e06f03-e33d-4aa3-ab40-2e22befa58d9
        Base,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "038fb80770082544b237d26518b5b447", FixedName = "ea-buttonsbar-top")] // 07b88f03-0870-4425-b237-d26518b5b447
        Top,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "038fb807e9bf95448dddfed5ad24b149", FixedName = "ea-buttonsbar-bottom")] // 07b88f03-bfe9-4495-8ddd-fed5ad24b149
        Bottom
    }
}
