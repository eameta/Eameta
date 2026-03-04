using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using Ea.Properties;

namespace Ea.Service
{
    /// <summary>
    /// 服务异常
    /// </summary>
    [Serializable]
    [GuidAttribute("91d77403-03c2-4876-8b9a-5f1dafb5c499")] //0374d791c20376488b9a5f1dafb5c499
    public class ServiceException: EaException
    {
        /// <summary>
        /// 服务异常
        /// </summary>
        public ServiceException()
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="innerException"></param>
        public ServiceException(Exception innerException)
            : base(innerException)
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="message"></param>
        public ServiceException(string message) : base(message)
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ServiceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ServiceException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
