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

using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("a6727931-81be-4c24-9f57-76a8a4e23cc8")] //317972a6be81244c9f5776a8a4e23cc8
    public sealed class BiciteMultiplePickerPopupMdiHeadDynamicPresence : AbstractDynamicPresence<MdiHead>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MdiHead current)
        {
            current.AddCss(MdiHeadCssName.Default);
            PickerPopupFunctionButton.EnsureOnHead(runningContext, current, PickerPopupFunction.Clear, PickerPopupFunction.Close);
        }
    }
}
