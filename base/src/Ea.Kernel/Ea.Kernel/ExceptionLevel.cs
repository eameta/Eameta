using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 异常类型
    /// </summary>
    public enum ExceptionLevel
    {
        /// <summary>
        /// 非法输入（用于提示纠正不正确数据）
        /// </summary>
        Invalid = 10,
        /// <summary>
        /// 警告（发生了可以纠正的错误，可能导致部分功能不正常）
        /// </summary>
        Warn = 20,
        /// <summary>
        /// 错误（可能导致局部故障）
        /// </summary>
        Error = 30,
        /// <summary>
        /// 致命（可能造成全局故障）
        /// </summary>
        Fatal = 40
    }
}
