using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 系统时间异常
    /// </summary>
    [Serializable]
    public class SystemTimeException : EaException
    {
        /// <summary>
        /// 系统时间异常
        /// </summary>
        public SystemTimeException()
        {
        }

        /// <summary>
        /// 系统时间异常
        /// </summary>
        /// <param name="message"></param>
        public SystemTimeException( string message ) : base( message )
        {
        }

        /// <summary>
        /// 系统时间异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        public SystemTimeException( string message, Exception exception ) : base( message, exception )
        {
        }

        /// <summary>
        /// 系统时间异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected SystemTimeException(SerializationInfo info, StreamingContext context)
            : base( info, context )
        {
        }
    }
}
