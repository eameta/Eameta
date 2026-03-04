using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 内核错误类型
    /// </summary>
    public enum KernelErrorType
    {
        /// <summary>
        /// 无错误
        /// </summary>
        None,
        /// <summary>
        /// 数据库连接为空（没有设置数据库连接）
        /// </summary>
        DbConnNull = 0x1,
        /// <summary>
        /// 数据库连接异常（如：连接超时）
        /// </summary>
        DbConnFail = 0x2,
        /// <summary>
        /// 其他问题
        /// </summary>
        Other = 0x4
    }
}
