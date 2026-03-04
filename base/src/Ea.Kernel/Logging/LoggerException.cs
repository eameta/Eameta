using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class LoggerException: EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected LoggerException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
