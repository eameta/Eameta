using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [EnumBfieldAttribute]
    public enum ActivityWorkItemType
    {
        /// <summary>
        /// 主办人
        /// </summary>
        Executor = 100,
        /// <summary>
        /// 抄送人
        /// </summary>
        Cc = 200,
        /// <summary>
        /// 分派人
        /// </summary>
        Assigner = 300

    }
}
