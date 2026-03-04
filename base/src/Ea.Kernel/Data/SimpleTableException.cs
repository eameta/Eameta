using System;
using System.Runtime.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// 简单表异常
    /// </summary>
    public class SimpleTableException : EaException
    {
        /// <summary>
        /// 简单表异常
        /// </summary>
        public SimpleTableException() : base(String.Empty)
        {
        }

        /// <summary>
        /// 简单表异常
        /// </summary>
        /// <param name="innerException"></param>
        public SimpleTableException(Exception innerException)
            : base((innerException == null ? String.Empty : innerException.Message), innerException)
        {
        }

        /// <summary>
        /// 简单表异常
        /// </summary>
        /// <param name="message"></param>
        public SimpleTableException(string message) : base(message)
        {
        }

        /// <summary>
        /// 简单表异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public SimpleTableException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 简单表异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected SimpleTableException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}