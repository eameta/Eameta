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
    [GuidAttribute("b4d77403-e67b-48ba-8176-db9b9cd2cdab")] //0374d7b47be6ba488176db9b9cd2cdab
    public enum InputGroupCssName
    {
        /// <summary>
        /// input组，用于包裹含有多个部分的输入框
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "input-group")]
        InputGroup,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "input-group-sm")]
        InputGroupSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "input-group-lg")]
        InputGroupLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssTarget(HtmlTag.Span)]
        [EnumCssName(EnumCssType.Inbuilt, "input-group-text")]
        InputGroupText,
        /// <summary>
        /// input组内前置组件
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "input-group-prepend")]
        [System.Obsolete]
        InputGroupPrepend,
        /// <summary>
        /// input组内后置组件
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "input-group-append")]
        [System.Obsolete]
        InputGroupAppend
    }
}
