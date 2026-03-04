using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public enum LikeMatchMode
    {
        /// <summary>
        /// 指定字符串在任意位置
        /// </summary>
        Any,
        /// <summary>
        /// 以指定字符串起始
        /// </summary>
        Start,
        /// <summary>
        /// 以指定字符串结束
        /// </summary>
        End,
        /// <summary>
        /// 高级匹配模式
        /// </summary>
        Advance
    }
}
