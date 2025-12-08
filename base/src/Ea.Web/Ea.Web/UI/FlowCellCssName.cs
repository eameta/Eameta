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
    [EnumCssTarget(typeof(FlowCell))]
    [EnumCssGroup]
    [GuidAttribute("09e67003-4cf2-43c8-a323-c7d12e12d48d")] //0370e609f24cc843a323c7d12e12d48d
    public enum FlowCellCssName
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
