using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 全部关闭
        /// </summary>
// ReSharper disable InconsistentNaming
        OFF = 255,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 致命
        /// </summary>
// ReSharper disable InconsistentNaming
        FATAL = 5,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 错误
        /// </summary>
// ReSharper disable InconsistentNaming
        ERROR = 4,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 警告
        /// </summary>
// ReSharper disable InconsistentNaming
        WARN = 3,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 信息
        /// </summary>
// ReSharper disable InconsistentNaming
        INFO = 2,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 调试
        /// </summary>
// ReSharper disable InconsistentNaming
        DEBUG = 1,
// ReSharper restore InconsistentNaming
        /// <summary>
        /// 全部打开
        /// </summary>
// ReSharper disable InconsistentNaming
        ALL = 0
// ReSharper restore InconsistentNaming
    }
}
