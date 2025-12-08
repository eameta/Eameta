using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式异常
    /// </summary>
    [Serializable]
    public class ExpressiveException: EaException
    {
        /// <summary>
        /// 表达式异常
        /// </summary>
        /// <param name="message"></param>
        public ExpressiveException(string message): base(message)
        {            
        }

        /// <summary>
        /// 表达式异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ExpressiveException(string message, Exception innerException)
            : base(message, innerException)
        {            
        }

        /// <summary>
        /// 表达式异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ExpressiveException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
