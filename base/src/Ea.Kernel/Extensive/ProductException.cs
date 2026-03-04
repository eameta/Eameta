using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class ProductException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ProductException(string message, Exception innerException): base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ProductException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
