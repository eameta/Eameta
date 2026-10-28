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

using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 分页条动态布局（完整）
    /// </summary>
    [GuidAttribute("bbd77403-2d35-4aae-b37e-1e803a770a11")] //0374d7bb352dae4ab37e1e803a770a11
    public sealed class PaginationFullDynamicPresence: AbstractDynamicPresence<Pagination>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, Pagination current)
        {
            Pagination.LoadTableBottom(current, 3);
        }
    }
}
