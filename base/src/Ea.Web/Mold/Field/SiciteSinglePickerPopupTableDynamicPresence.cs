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

using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Web.UI.Presentation.Dynamic;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("a0d77403-3da3-429d-bc2b-4194deb0bae3")] //0374d7a0a33d9d42bc2b4194deb0bae3
    public sealed class SiciteSinglePickerPopupTableDynamicPresence : AbstractBentityTableDynamicPresence
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, Table current)
        {
            BentityAppearanceTable appearanceList = GetAppearanceTable(runningContext, parent, current);
            appearanceList.LoadSinglePicker(runningContext, designing, current);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentityAppearance"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override BentityAppearanceTable GetDefaultTable(IRunningContext runningContext, BentityAppearance bentityAppearance, Table root)
        {
            return bentityAppearance.DefaultTable;
        }
    }
}
