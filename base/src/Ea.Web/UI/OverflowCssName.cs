using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [EnumCssGroup]
    [GuidAttribute("b9646f03-4531-41cb-b7e9-95ec142797c2")] //036f64b93145cb41b7e995ec142797c2
    public enum OverflowCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-auto")]
        OverflowAuto,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "overflow-hidden")]
        OverflowHidden
    }
}
