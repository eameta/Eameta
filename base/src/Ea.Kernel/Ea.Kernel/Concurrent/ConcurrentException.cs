using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Concurrent
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class ConcurrentException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public ConcurrentException(string message): base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ConcurrentException(string message, Exception innerException): base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ConcurrentException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
