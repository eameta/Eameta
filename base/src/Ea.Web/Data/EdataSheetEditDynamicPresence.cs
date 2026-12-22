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
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Web.UI.Designable;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("8f056d03-6f59-40e7-a509-52913de31bec")] //036d058f596fe740a50952913de31bec
    sealed class EdataSheetEditDynamicPresence : EdataSheetDynamicPresence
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
        /// <param name="bfieldItem"></param>s
        /// <param name="designing"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        protected override bool TryCreateControl(IRunningContext runningContext, BentityAppearanceSheetBfieldItem bfieldItem, bool designing, out Control control)
        {
            control = bfieldItem.CreateEditControl(runningContext, designing);
            if (control == null)
            {
                control = bfieldItem.CreateViewControl(runningContext, designing);
            }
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

            ChildBfieldDynamicTable childBfieldDynamicTable = contentControl as ChildBfieldDynamicTable;
            if (childBfieldDynamicTable == null)
            {
                return;
            }

            LoadChildBfieldDynamicTableDynamicPresence(runningContext, childBfieldDynamicTable);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dynamicGrid"></param>
        private void LoadChildBfieldDynamicTableDynamicPresence(IRunningContext runningContext, ChildBfieldDynamicTable dynamicGrid)
        {
            dynamicGrid.AddCss(TableCssName.Table, TableCssName.DynamicTable);

            AbstractChildBfield childBfield = runningContext.Service<IBentityService>().Get(dynamicGrid.EntityName).Get(dynamicGrid.BfieldName).As<AbstractChildBfield>();
            Bentity childBentity = childBfield.ChildBentity;
            BentityAppearance childBentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(childBentity.EntityName);

            foreach (BentityAppearanceTableColumn appearanceListColumn in childBentityAppearance.DefaultTable.Columns)
            {
                BentityAppearanceTableBfieldColumn appearanceListBfield = appearanceListColumn as BentityAppearanceTableBfieldColumn;
                if (appearanceListBfield == null)
                {
                    continue;
                }

                // 跳过主键字段、所属主表字段、顺序字段、与主表同步的字段
                if (ChildBfieldColumnFilter.IsIgnored(runningContext, childBfield, appearanceListBfield.Bfield))
                {
                    continue;
                }

                ControlCreationOptions creationOptions = new ControlCreationOptions(dynamicGrid, null);
                creationOptions.Bfield = appearanceListBfield.Bfield;

                Control editControl;
                if (!ControlAnatomy.TryCreateBfield(runningContext, creationOptions, out editControl, DataControlTargets.Edit, DataControlTargets.View))
                {
                    continue;
                }

                dynamicGrid.Controls.Add(editControl);
            }
        }

    }
}
