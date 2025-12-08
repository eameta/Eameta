using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Data.Appearance;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("b4d37403-38b3-40ba-87fd-ba9fdeaf5ad1")] //0374d3b4b338ba4087fdba9fdeaf5ad1
    sealed class AddMdiHeadDynamicPresence: AbstractDynamicPresence<MdiHead>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MdiHead root)
        {
            root.AddCss(MdiHeadCssName.Default);
        }
    }
}
