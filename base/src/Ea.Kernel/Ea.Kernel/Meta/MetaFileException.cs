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
    public class MetaFileException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public MetaFileException(string message): base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public MetaFileException(string message, Exception innerException): base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected MetaFileException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
