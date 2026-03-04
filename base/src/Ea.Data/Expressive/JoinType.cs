using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public enum JoinType
    {
        /// <summary>
        /// 无
        /// </summary>
        None = Int32.MinValue,
        /// <summary>
        /// 内连接
        /// </summary>
        InnerJoin = 0,
        /// <summary>
        /// 外连接
        /// </summary>
        FullJoin = 4,
        /// <summary>
        /// 外左连接
        /// </summary>
        LeftOuterJoin = 1,
        /// <summary>
        /// 外右连接
        /// </summary>
        RightOuterJoin = 2
    }
}
