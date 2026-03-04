using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据路径异常
    /// </summary>
    [Serializable]
    public class MetaPathException: MetaException
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaPathException()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public MetaPathException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public MetaPathException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected MetaPathException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
