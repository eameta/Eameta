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
    [GuidAttribute("bcd77403-14ed-4e48-bc14-607c54ced433")] //0374d7bced14484ebc14607c54ced433
    public enum ProgressCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "progress")]
        Progress,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "progress-bar")]
        ProgressBar,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "progress-bar-striped")]
        ProgressBarStriped,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Div)]
        [EnumCssName(EnumCssType.Inbuilt, "progress-bar-animated")]
        ProgressBarAnimated
    }
}
