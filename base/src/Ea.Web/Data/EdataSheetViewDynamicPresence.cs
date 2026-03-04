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
        protected override BentityAppearanceSheet GetSheet(IRunningContext runningContext, Sheet root, BentityAppearance bentityAppearance)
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
