using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 内核准备步骤
    /// </summary>
    public interface IKernelPreparation
    {
        /// <summary>
        /// 执行本步骤的启动动作
        /// </summary>
        /// <param name="runningContext"></param>
        void Execute(IRunningContext runningContext);
    }
}
