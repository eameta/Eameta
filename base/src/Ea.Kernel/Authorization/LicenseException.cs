using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 许可证相关异常
    /// </summary>
    public class LicenseException : EaException
    {
        /// <summary>
        /// 许可证相关异常
        /// </summary>
        /// <param name="message"></param>
        public LicenseException(string message) : base(message)
        {
        }

        /// <summary>
        /// 许可证相关异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public LicenseException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 许可证相关异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected LicenseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
