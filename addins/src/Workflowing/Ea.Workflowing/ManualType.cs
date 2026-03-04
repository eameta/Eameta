using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 人工节点类型
    /// </summary>
    public enum ManualType
    {
        /// <summary>
        /// 审批
        /// </summary>
        AgreeOrRefuse,
        /// <summary>
        /// 办理
        /// </summary>
        Done,
        /// <summary>
        /// 抄送
        /// </summary>
        Cc
    }
}
