using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 主办人为空时采取的措施
    /// </summary>
    public enum ManualNobodyMeasure
    {
        /// <summary>
        /// 自动通过
        /// </summary>
        Agree,
        /// <summary>
        /// 转交管理员
        /// </summary>
        ForwardAdmin
    }
}
