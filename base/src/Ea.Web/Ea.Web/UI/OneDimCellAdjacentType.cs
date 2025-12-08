using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 一维单元格相邻关系
    /// </summary>
    public enum OneDimCellAdjacentType
    {
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 绑定下一格
        /// </summary>
        BindingNext,
        /// <summary>
        /// 此后断行
        /// </summary>
        BreakLine
    }
}
