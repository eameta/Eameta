using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlAnatomyPoolInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            return ControlAnatomy.GetPool(runningContext.Kernel).Inspect();
        }
    }
}
