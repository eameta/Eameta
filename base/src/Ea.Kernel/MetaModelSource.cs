using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 元模型来源类型
    /// </summary>
    [Flags]
    public enum MetaModelSource
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 基础级
        /// </summary>
        Basic = 0x1,
        /// <summary>
        /// 行业级
        /// </summary>
        Special = 0x2,
        /// <summary>
        /// 实施级
        /// </summary>
        Implement = 0x4
    }
}
