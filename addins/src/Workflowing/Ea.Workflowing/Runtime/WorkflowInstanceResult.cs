using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 流程执行结果
    /// </summary>
    [EnumBfieldAttribute]
    public enum WorkflowInstanceResult
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 处理中
        /// </summary>
        Processing = 50,
        /// <summary>
        /// 拒绝
        /// </summary>
        Refuse = 100,
        /// <summary>
        /// 同意
        /// </summary>
        Agree = 200
    }
}
