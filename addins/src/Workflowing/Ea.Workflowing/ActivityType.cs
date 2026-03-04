using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    public enum ActivityType
    {
        /// <summary>
        /// 发起
        /// </summary>
        Start,
        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        Join,
        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        Split,
        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        ActionSet,
        /// <summary>
        /// 人工
        /// </summary>
        Manual,
        /// <summary>
        /// 前加签
        /// </summary>
        PreManual,
        /// <summary>
        /// 后加签
        /// </summary>
        PostManual,
        /// <summary>
        /// 结束
        /// </summary>
        End
    }
}
