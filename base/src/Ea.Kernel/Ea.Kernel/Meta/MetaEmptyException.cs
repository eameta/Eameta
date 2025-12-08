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
    public class MetaEmptyException: MetaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public MetaEmptyException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public MetaEmptyException(string message, Exception innerException) : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected MetaEmptyException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
