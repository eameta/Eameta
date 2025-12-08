using System;
using System.Runtime.Serialization;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class FormatStringException : EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public FormatStringException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public FormatStringException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected FormatStringException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}