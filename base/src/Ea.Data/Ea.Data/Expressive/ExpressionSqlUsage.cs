using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 表达式在SQL语句中的用途
    /// </summary>
    public enum ExpressionSqlUsage
    {
        /// <summary>
        /// 用于条件
        /// </summary>
        Condition,
        /// <summary>
        /// 用于值（赋值、选择、分组、排序）
        /// </summary>
        Value
    }
}
