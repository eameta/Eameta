using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Service
{
    /// <summary>
    /// 服务状态
    /// </summary>
    public enum ServiceStatus
    {
        /// <summary>
        /// 停止
        /// </summary>
        None,
        /// <summary>
        /// 运行
        /// </summary>
        Run,
        /// <summary>
        /// 警告
        /// </summary>
        Warn,
        /// <summary>
        /// 异常
        /// </summary>
        Error
    }
}
