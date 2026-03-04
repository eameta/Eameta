using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("4e177e03-e489-4db8-8c42-14e410981c6f")] //037e174e89e4b84d8c4214e410981c6f
    [Serializable]
    public class WorkflowException : EaException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public WorkflowException(string message) : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public WorkflowException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected WorkflowException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
