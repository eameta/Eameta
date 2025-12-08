using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class CustomException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public CustomException(string message): base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public CustomException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected CustomException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
