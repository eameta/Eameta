using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据脏读异常
    /// </summary>
    [Serializable]
    public class MetaDirtyException: MetaException
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaDirtyException()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public MetaDirtyException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public MetaDirtyException(string message, Exception innerException) : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected MetaDirtyException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
