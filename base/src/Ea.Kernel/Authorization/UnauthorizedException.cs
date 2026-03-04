using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class UnauthorizedException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public UnauthorizedException(string message): base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public UnauthorizedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected UnauthorizedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="silence"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static bool ReturnOrThrow(bool silence, string message)
        {
            if (silence)
            {
                return false;
            }
            throw new UnauthorizedException(message);
        }
    }
}
