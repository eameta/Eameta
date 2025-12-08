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
            appearanceList.LoadColumns(runningContext, designing, root, listColumn =>
                {
                    return listColumn is BentityAppearanceTableBfieldColumn && ((BentityAppearanceTableBfieldColumn)listColumn).Bfield == appearanceList.Parent.Bentity.ParentBfield;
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
