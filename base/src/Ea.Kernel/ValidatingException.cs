using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 验证异常
    /// </summary>
    [Serializable]
    public class ValidatingException : EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public ValidatingException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ValidatingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ValidatingException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 键值（用于定位验证异常，比如在客户端通过键值查找）
        /// </summary>
        public virtual string Key
        {
            get;
        }

        /// <summary>
        /// 其它可用键值
        /// </summary>
        public virtual string[] OtherKeys
        {
            get;
        }

        /// <summary>
        /// 尝试在异常链中查找验证异常
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="validatingException"></param>
        /// <returns></returns>
        public static bool TryFind(Exception ex, out ValidatingException validatingException)
        {
            ArgumentValidation.CheckNull(nameof(ex), ex);

            Exception current = ex;
            do
            {
                if (current is ValidatingException)
                {
                    validatingException = (ValidatingException)current;
                    return true;
                }
                current = current.InnerException;
            } while (current != null);

            validatingException = null;
            return false;
        }
    }
}
