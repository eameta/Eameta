using System;
using System.Runtime.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class DataIslandException : EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public DataIslandException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public DataIslandException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
                
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected DataIslandException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}