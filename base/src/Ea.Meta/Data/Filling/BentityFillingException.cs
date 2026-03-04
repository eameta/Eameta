using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class BentityFillingException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public BentityFillingException(string message): base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public BentityFillingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected BentityFillingException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
