using Ea.Data.Properties;
using System;
using System.Runtime.Serialization;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 数据库连接为空异常
    /// </summary>
    [Serializable]
    public class ConnectionNullException : ConnectionException
    {
        /// <summary>
        /// 数据库连接为空异常
        /// </summary>
        public ConnectionNullException()
        {
        }

        /// <summary>
        /// 数据库连接为空异常
        /// </summary>
        /// <param name="message"></param>
        public ConnectionNullException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// 数据库连接为空异常
        /// </summary>
        /// <param name="innerException"></param>
        public ConnectionNullException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// 数据库连接为空异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ConnectionNullException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 数据库连接为空异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ConnectionNullException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}