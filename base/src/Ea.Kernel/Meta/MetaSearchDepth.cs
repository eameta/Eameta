using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据项搜索深度
    /// </summary>
    public enum MetaSearchDepth
    {
        /// <summary>
        /// 自身
        /// </summary>
        Self,
        /// <summary>
        /// 自身以及直接子节点
        /// </summary>
        Children,
        /// <summary>
        /// 自身以及直接或间接下级节点
        /// </summary>
        Descendant
    }
}
