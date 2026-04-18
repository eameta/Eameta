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
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 页面风格
    /// </summary>
    [Flags]
    public enum PageStyle
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 自动（根据系统而定）
        /// </summary>
        Auto = 0x1,
        /// <summary>
        /// 定宽，即container
        /// </summary>
        Container = 0x2,
        /// <summary>
        /// 流体，即container-fluid
        /// </summary>
        Fluid = 0x4,
        /// <summary>
        /// 整高，即d-flex, flex-column, h-100
        /// </summary>
        Height100 = 0x8,
        /// <summary>
        /// 响应式整高，在小屏时整高失效，即d-flex, flex-column, h-100-r
        /// </summary>
        Height100R = 0x10,
        /// <summary>
        /// 流式且响应式整高，即container-fluid, d-flex, flex-column, h-100
        /// </summary>
        FluidHeight100R = Fluid | Height100R
    }
}
