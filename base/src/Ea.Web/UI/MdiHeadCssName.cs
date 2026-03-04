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
    [EnumCssTarget(typeof(MdiHead))]
    [EnumCssGroup]
    [GuidAttribute("b7d77403-bc80-4579-a450-ffe8e8c693e9")] //0374d7b780bc7945a450ffe8e8c693e9
    public enum MdiHeadCssName
    {
        /// <summary>
        /// 默认页头样式
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7b7a726b34595a8fbbecd73455f", FixedName = "ea-mdihead")]
        Default
    }
}
