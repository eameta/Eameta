using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 动作触发时机
    /// </summary>
    public enum ActionInvokingMoment
    {
        /// <summary>
        /// 立即
        /// </summary>
        Immediately,
        /// <summary>
        /// 后继
        /// </summary>
        Sequence
    }
}
