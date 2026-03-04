using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("6a747703-fc86-4798-b43c-47e1df1cddc5")] //0377746a86fc9847b43c47e1df1cddc5
    public sealed class SinglePickerPopupMdiHeadDynamicPresence : AbstractDynamicPresence<MdiHead>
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
        }
    }
}
