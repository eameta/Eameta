using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 表单类型
    /// </summary>
    public enum BentityType
    {
        /// <summary>
        /// 普通表
        /// </summary>
        Normal,
        /// <summary>
        /// 树形表
        /// </summary>
        Tree,
        /// <summary>
        /// 字典表（即整数标识表）
        /// </summary>
        IntId,
        /// <summary>
        /// 无标识表
        /// </summary>
        WithoutId,
        /// <summary>
        /// 摘要表
        /// </summary>
        Digest,
        /// <summary>
        /// 自动（表和数据皆为自动产生，如：多级分类的展开表）
        /// </summary>
        Automatic,
        /// <summary>
        /// 视图
        /// </summary>
        View
    }
}
