using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 日志异常
    /// </summary>
    [Serializable]
    public class LogException: EaException
    {
        /// <summary>
        /// 日志异常
        /// </summary>
        public LogException() : base(String.Empty)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="innerException"></param>
        public LogException(Exception innerException)
            : base((innerException == null ? String.Empty : innerException.Message), innerException)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="message"></param>
        public LogException(string message) : base(message)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public LogException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected LogException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
