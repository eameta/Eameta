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
        protected override BentityAppearanceSheet GetSheet(IRunningContext runningContext, Sheet root, BentityAppearance bentityAppearance)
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

                // 跳过所属主表字段
                if (childBentity.ParentBfield == appearanceListBfield.Bfield)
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
