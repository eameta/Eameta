using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 样式表类型
    /// </summary>
    public enum CssType
    {
        /// <summary>
        /// 必要重要样式（必须加载在页面头部加载，优先级最高，顺序在最前）
        /// </summary>
        NecessaryImportant,
        /// <summary>
        /// 必要普通样式（必须加载在页面头部加载，优先级低于重要脚本，顺序在必要重要样式之后）
        /// </summary>
        NecessaryNormal,
        /// <summary>
        /// 可选样式（在页面头部加载，但可根据页面配置来决定加载与否）
        /// </summary>
        Optional,
        /// <summary>
        /// 私有样式（由控件来决定是否加载，且加载位置与控件相同）
        /// </summary>
        Private
    }
}
