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
using Ea.Data;
using Ea.Globalization;
using Ea.UI;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Web.UI.Presentation.Dynamic;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("d8d57403-9c6c-40d8-aec1-065dd4957dea")] //0374d5d86c9cd840aec1065dd4957dea
    public sealed class ChildBfieldViewTableDynamicPresence : AbstractBentityTableDynamicPresence
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, Table root)
        {
            BentityAppearanceTable appearanceList = GetAppearanceTable(runningContext, parent, root);
            AbstractChildBfield childBfield = appearanceList.Parent.Bentity.GetChildBfield();
            appearanceList.LoadColumns(runningContext, designing, root, listColumn =>
                {
                    return listColumn is BentityAppearanceTableBfieldColumn bfieldColumn
                        && (bfieldColumn.Bfield is IAutoBfield
                            || ChildBfieldColumnFilter.IsIgnored(runningContext, childBfield, bfieldColumn.Bfield));
                });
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
