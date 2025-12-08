using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 内核错误异常（比如：未设置数据库连接）
    /// </summary>
    [Serializable]
    public class KernelErrorException: EaException
    {
        /// <summary>
        /// 内核尚未配置异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="errorType"></param>
        public KernelErrorException(string message, KernelErrorType errorType)
            : this(message, errorType, null)
        {
        }

        /// <summary>
        /// 内核尚未配置异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="errorType"></param>
        /// <param name="exception"></param>
        public KernelErrorException(string message, KernelErrorType errorType, Exception exception)
            : base(ExceptionLevel.Fatal, message, exception)
        {
            ErrorType = errorType;
        }

        /// <summary>
        /// 内核尚未配置异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected KernelErrorException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public KernelErrorType ErrorType
        {
            get;
        }
    }
}
