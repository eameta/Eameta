using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 基本类型（注意：SByte-UInt64为无符号数值，Byte-Double为有符号数值，分别按精度排序）
    /// </summary>
    public enum BaseType
    {
        Null,
        Boolean,
        Char,
        Comb,
        DateTime,
        String,

        SByte,
        UInt16,
        UInt32,
        UInt64,

        Byte,
        Int16,
        Int32,
        Int64,
        Decimal,
        Single,
        Double,
        /// <summary>
        /// 其它类型
        /// </summary>
        Other
    }
}
