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

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[EnumCssTarget(typeof(TabControl))]
[EnumCssGroup]
[GuidAttribute("5a92a303-907a-4ab6-a85f-40c0f6b059c4")] //03a3925a7a90b64aa85f40c0f6b059c4
public enum TabControlCssName
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssName(EnumCssType.Meta, "03a3925aab791547986461f2aba22b93", FixedName = TabControl.BASE_CSS_NAME)]
    Base
}
