using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 动作限制方式
    /// </summary>
    public enum ActionLimitType
    {
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 防抖（指定时间内重复发生的动作被忽略，只执行最后一次）
        /// </summary>
        Debounce,
        /// <summary>
        /// 限流（估计时间间隔内，只执行相同动作一次）
        /// </summary>
        Throttling
    }
}
