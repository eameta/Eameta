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

using Ea.Web.Css;
using Ea.Web.Mold;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[EnumCssGroup]
[GuidAttribute("53889d03-83b4-49ff-ad5f-75805395d1e0")] //039d8853b483ff49ad5f75805395d1e0
public enum DashboardCssName
{
    /// <summary>
    /// 页面
    /// </summary>
    [EnumCssTarget(typeof(Dashboard))]
    [EnumCssName(EnumCssType.Meta, "039d8855de6f94408f6f2d5e3e963882", FixedName = "ea-dhbd-page")]
    Page,
    /// <summary>
    /// 
    /// </summary>
    [EnumCssTarget(typeof(DashboardPanel))]
    [EnumCssName(EnumCssType.Meta, "039d88570fdf1844b5a7c3015654f7cb", FixedName = "ea-dhbd-panel")]
    Panel
}
