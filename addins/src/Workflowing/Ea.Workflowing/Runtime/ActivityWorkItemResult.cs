using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 工作项处理结果
    /// </summary>
    [EnumBfield]
    public enum ActivityWorkItemResult
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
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
