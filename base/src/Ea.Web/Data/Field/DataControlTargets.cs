using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [Flags]
    public enum DataControlTargets
    {
        /// <summary>
        /// 
        /// </summary>
        None = 0,
        /// <summary>
        /// 查看
        /// </summary>
        View = 0x1,
        /// <summary>
        /// 编辑
        /// </summary>
        Edit = 0x2,
        /// <summary>
        /// 其它（非查看和编辑）
        /// </summary>
        Other = 0x4,
        /// <summary>
        /// 全部
        /// </summary>
        All = View | Edit | Other
    }
}
