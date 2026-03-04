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
    [EnumCssTarget(HtmlTag.Div)]
    [EnumCssGroup]
    [GuidAttribute("d2d57403-19f0-44a6-9dd5-3f32944f5973")] //0374d5d2f019a6449dd53f32944f5973
    public enum BtnGroupCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-toolbar")]
        BtnToolbar,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-group")]
        BtnGroup,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-group-lg")]
        BtnGroupLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-group-sm")]
        BtnGroupSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "btn-group-vertical")]
        BtnGroupVertical
    }
}
