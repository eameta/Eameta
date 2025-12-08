using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 动作接口，封装用户数据、操作等，用于执行
    /// </summary>
    public interface IAct
    {
        /// <summary>
        /// 预验证（本步骤不是必要的，不能改变数据，用于在执行前检查数据等，避免提交后检查导致的回滚开销）
        /// </summary>
        /// <param name="runningContext"></param>
        void Precheck(IRunningContext runningContext);

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="runningContext"></param>
        void Execute(IRunningContext runningContext);
    }
}
