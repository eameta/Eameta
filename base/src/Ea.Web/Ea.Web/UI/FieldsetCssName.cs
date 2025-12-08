using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 表单区域
    /// </summary>
    [EnumCssTarget(typeof(HtmlFieldset))]
    [EnumCssGroup]
    [GuidAttribute("a4d77403-0dcf-424d-b3ec-422001bd254c")] //0374d7a4cf0d4d42b3ec422001bd254c
    public enum FieldsetCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036c87fd17ad254b8d07ae64e1cc7c87", FixedName = "ea-fieldset")]
        Normal
    }
}
