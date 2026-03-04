using System;
using System.Runtime.Serialization;

namespace Ea.Concurrent
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class LockExistedException : ConcurrentException
    {
        /// <summary>
        /// 创建 <see cref="LockExistedException"/> 对象的新实例。
        /// </summary>
        /// <param name="message"></param>
        public LockExistedException( string message )
            : base( message )
        {
        }

        /// <summary>
        /// 创建 <see cref="LockExistedException"/> 对象的新实例。
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public LockExistedException( string message, Exception innerException )
            : base(message, innerException)
        {
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected LockExistedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}