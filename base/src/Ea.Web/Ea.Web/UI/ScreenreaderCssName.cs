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
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [GuidAttribute("bfd77403-d729-4bcd-ba2e-ad3472d93370")] //0374d7bf29d7cd4bba2ead3472d93370
    public enum ScreenreaderCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sr-only")]
        SrOnly,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "sr-only-focusable")]
        SrOnlyFocusable
    }
}
