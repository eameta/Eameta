using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 可视为常量的类型枚举
    /// </summary>
    [Flags]
    public enum InvariableTypes
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 日期时间
        /// </summary>
        DateTime = 0x1,
        /// <summary>
        /// 会话
        /// </summary>
        Identity = 0x2,
        /// <summary>
        /// 全部
        /// </summary>
        All = DateTime | Identity
    }
}
