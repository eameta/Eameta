using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 字段可访问性
    /// </summary>
    [Flags]
    public enum BfieldAccess
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 可读
        /// </summary>
        Readable = 1,
        /// <summary>
        /// 可写
        /// </summary>
        Writable = 2
    }
}
