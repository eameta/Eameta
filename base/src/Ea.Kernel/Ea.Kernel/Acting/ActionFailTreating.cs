using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 动作失败处理方式
    /// </summary>
    public enum ActionFailTreating
    {
        /// <summary>
        /// 中断
        /// </summary>
        Break,
        /// <summary>
        /// 忽略
        /// </summary>
        Ignore,
        /// <summary>
        /// 中断并执行替代动作
        /// </summary>
        BreakStead,
        /// <summary>
        /// 忽略并执行替代动作
        /// </summary>
        IgnoreStead
    }
}
