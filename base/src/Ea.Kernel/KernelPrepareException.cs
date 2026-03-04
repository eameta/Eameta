using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 内核准备异常
    /// </summary>
    [Serializable]
    public class KernelPrepareException: EaException
    {
        private readonly bool renewKernel;

        /// <summary>
        /// 内核准备异常
        /// </summary>
        /// <param name="renewKernel"></param>
        public KernelPrepareException(bool renewKernel)
        {
            this.renewKernel = renewKernel;
        }

        /// <summary>
        /// 内核准备异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="renewKernel"></param>
        public KernelPrepareException(string message, bool renewKernel): base(message)
        {
            this.renewKernel = renewKernel;
        }

        /// <summary>
        /// 内核准备异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="renewKernel"></param>
        public KernelPrepareException(string message, Exception exception, bool renewKernel)
            : base(message, exception)
        {
            this.renewKernel = renewKernel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected KernelPrepareException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 是否重新创建内核
        /// </summary>
        public bool RenewKernel
        {
            get { return renewKernel; }
        }
    }
}
