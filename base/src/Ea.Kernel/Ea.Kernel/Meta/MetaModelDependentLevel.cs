using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 元模型之间的依赖程度
    /// </summary>
    public enum MetaModelDependentLevel
    {
        /// <summary>
        /// 不依赖
        /// </summary>
        None = 0,
        /// <summary>
        /// 依赖但可断开
        /// </summary>
        Breakable = 1,
        /// <summary>
        /// 强依赖
        /// </summary>
        Strong = 2
    }
}
