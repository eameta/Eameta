using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Operational;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 普通页头
    /// </summary>
    [GuidAttribute("46d18903-285a-4a94-b414-4e65424a21aa")] //0389d1465a28944ab4144e65424a21aa
    public sealed class NormalHeadDynamicPresence: AbstractDynamicPresence<MdiHead>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MdiHead host)
        {
            host.AddCss(MdiHeadCssName.Default);
        }
    }
}
