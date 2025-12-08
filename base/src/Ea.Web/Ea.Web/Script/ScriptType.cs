using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Script
{
    /// <summary>
    /// 脚本类型
    /// </summary>
    public enum ScriptType
    {
        /// <summary>
        /// 必要重要脚本（必须加载在页面头部加载，优先级最高，顺序在最前）
        /// </summary>
        NecessaryImportant,
        /// <summary>
        /// 必要普通脚本（必须加载在页面头部加载，优先级低于重要脚本，顺序在必要重要脚本之后）
        /// </summary>
        NecessaryNormal,
        /// <summary>
        /// 模块化脚本（由控件来决定是否加载，且加载位置与控件相同）
        /// </summary>
        Module
    }
}
