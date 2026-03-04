using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class DataContextException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public DataContextException(string message): base(message)
        {            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public DataContextException(string message, Exception innerException): base(message, innerException)
        {            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected DataContextException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
