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
    [EnumCssTarget(typeof(OneDimCell))]
    [EnumCssGroup]
    [GuidAttribute("b9d77403-47e3-450f-bb23-1d75f97794df")] //0374d7b9e3470f45bb231d75f97794df
    public enum OneDimCellCssName
    {
        /// <summary>
        /// 标题格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-title")]
        Title,
        /// <summary>
        /// 与标题格配合使用（顶对齐）
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-title-top")]
        TitleTop,
        /// <summary>
        /// 标题格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-group")]
        Group,
        /// <summary>
        /// 内容格
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-content")]
        Content
    }
}
