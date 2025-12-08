using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式解析异常
    /// </summary>
    [Serializable]
    public class ExpressiveParseException: ExpressiveException
    {
        /// <summary>
        /// 表达式解析异常
        /// </summary>
        /// <param name="message"></param>
        public ExpressiveParseException(string message): base(message)
        {            
        }

        /// <summary>
        /// 表达式解析异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ExpressiveParseException(string message, Exception innerException)
            : base(message, innerException)
        {            
        }

        /// <summary>
        /// 
        /// </summary>
        public string Markdown
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式解析异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ExpressiveParseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
