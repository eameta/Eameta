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
    public class DataTypeException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public DataTypeException(string message): base(message)
        {            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public DataTypeException(string message, Exception innerException)
            : base(message, innerException)
        {            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected DataTypeException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
