using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class MetaException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaException()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public MetaException(string message): base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public MetaException(string message, Exception innerException): base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected MetaException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
