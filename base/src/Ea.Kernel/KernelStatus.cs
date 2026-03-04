using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 内核状态
    /// </summary>
    public enum KernelStatus
    {
        /// <summary>
        /// 初始态（需要进入初始化启动）
        /// </summary>
        Initial,
        /// <summary>
        /// 正常态（不进入初始化启动）
        /// </summary>
        Normal,
        /// <summary>
        /// 异常态（不进入初始化启动，定时尝试恢复）
        /// </summary>
        Error,
        /// <summary>
        /// 致命态（不进入初始化启动，不尝试恢复，需要人工干预）
        /// </summary>
        Fatal
    }
}
