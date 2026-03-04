using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 折叠
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("d9d57403-cfaa-4051-b7dd-bfa97ea34e99")] //0374d5d9aacf5140b7ddbfa97ea34e99
    public enum CollapseCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "collapse")]
        Collapse,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "collapse-horizontal")]
        CollapseHorizontal,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
        [EnumCssName(EnumCssType.Inbuilt, "show")]
        Show
    }
}
