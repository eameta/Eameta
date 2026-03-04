using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 代码错误导致的异常，一般不捕捉本异常，以便于及时发现错误。
    /// </summary>
    [Serializable]
    public class CodeException: EaException
    {
        /// <summary>
        /// 代码错误导致的异常，一般不捕捉本异常，以便于及时发现错误。
        /// </summary>
        /// <param name="message"></param>
        public CodeException(string message): base(message)
        {
        }

        /// <summary>
        /// 代码错误导致的异常，一般不捕捉本异常，以便于及时发现错误。
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public CodeException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected CodeException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
