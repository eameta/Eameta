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
    [EnumCssGroup]
    [EnumCssTarget(typeof(AbstractHtmlElementControl))]
    [GuidAttribute("bfd77403-0b46-4476-8cf4-a09b30bb0c2b")] //0374d7bf460b76448cf4a09b30bb0c2b
    public enum ShadowCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "shadow")]
        Shadow,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "shadow-sm")]
        ShadowSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "shadow-lg")]
        ShadowLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "shadow-none")]
        ShadowNone
    }
}
