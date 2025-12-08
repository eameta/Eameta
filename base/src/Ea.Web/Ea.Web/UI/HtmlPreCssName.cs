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
    [EnumCssTarget(HtmlTag.Pre)]
    [EnumCssGroup]
    [GuidAttribute("b2d77403-67b5-4093-b813-cf468781f26d")] //0374d7b2b5679340b813cf468781f26d
    public enum HtmlPreCssName
    {
        /// <summary>
        /// 可滚动
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pre-scrollable")]
        Scrollable,
        /// <summary>
        /// 朴素格式
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "pre-wrapable")]
        Wrapable
    }
}
