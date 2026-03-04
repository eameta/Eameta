using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 协作顺序
    /// </summary>
    [EnumBfieldAttribute]
    public enum ManualWorkOrder
    {
        /// <summary>
        /// 并行
        /// </summary>
        Concurrent,
        /// <summary>
        /// 串行
        /// </summary>
        Sequential
    }
}
