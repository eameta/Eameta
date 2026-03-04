using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AddinManagerInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            return runningContext.Kernel.Addin.Inspect();
        }
    }
}
