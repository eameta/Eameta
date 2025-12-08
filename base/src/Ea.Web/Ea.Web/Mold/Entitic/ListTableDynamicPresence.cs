using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Web.UI.Presentation.Dynamic;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("36de7403-49fc-4799-b371-645231ef29ae")] //0374de36fc499947b371645231ef29ae
    public sealed class ListTableDynamicPresence : AbstractBentityTableDynamicPresence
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
            appearanceList.LoadTableDynamicPresence(runningContext, designing, true, root);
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
