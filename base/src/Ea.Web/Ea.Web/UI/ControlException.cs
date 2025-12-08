using System;
using System.Runtime.Serialization;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件异常
    /// </summary>
    [Serializable]
    public class ControlException : EaException
    {
        /// <summary>
        /// 控件异常
        /// </summary>
        public ControlException()
        {
        }

        /// <summary>
        /// 控件异常
        /// </summary>
        /// <param name="message"></param>
        public ControlException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// 控件异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ControlException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 控件异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ControlException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}