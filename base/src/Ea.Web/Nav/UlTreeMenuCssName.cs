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

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssTarget(typeof(UlTreeMenu))]
    [EnumCssGroup]
    [GuidAttribute("a2d77403-7e3e-4c74-b92d-f8097775611e")] //0374d7a23e7e744cb92df8097775611e
    public enum UlTreeMenuCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7a26a420944bcec9983866e6e4f", FixedName = "ea-nav-normal")]
        Normal
    }
}
