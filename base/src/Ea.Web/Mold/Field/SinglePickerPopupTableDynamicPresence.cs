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
    public sealed class SinglePickerPopupTableDynamicPresence : AbstractBentityTableDynamicPresence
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
