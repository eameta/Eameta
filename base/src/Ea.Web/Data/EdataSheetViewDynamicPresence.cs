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
using Ea.Data.Algorithmic;
using Ea.Web.Data.Appearance;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Field;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("8f056d03-b637-4e11-9f8e-307920a4880a")] //036d058f37b6114e9f8e307920a4880a
    public sealed class EdataSheetViewDynamicPresence : EdataSheetDynamicPresence
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <param name="bentityAppearance"></param>
        /// <returns></returns>
        protected override BentityAppearanceSheet GetSheet(IRunningContext runningContext, FormPanel root, BentityAppearance bentityAppearance)
        {
            return bentityAppearance.DefaultSheet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfieldItem"></param>
        /// <param name="designing"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        protected override bool TryCreateControl(IRunningContext runningContext, BentityAppearanceSheetBfieldItem bfieldItem, bool designing, out Control control)
        {
            control = bfieldItem.CreateViewControl(runningContext, designing);
            return control != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="contentControl"></param>
        protected override void ProcessContentControl(IRunningContext runningContext, Control contentControl)
        {
            base.ProcessContentControl(runningContext, contentControl);

            ChildBfieldView childBfieldView = contentControl as ChildBfieldView;
            if (childBfieldView == null)
            {
                return;
            }

            childBfieldView.Append(new Table().AddCss(TableCssName.Table, TableCssName.Second).SetDynamicPresence(runningContext.Kernel.GetTypeId<ChildBfieldViewTableDynamicPresence>()));
        }
    }
}
