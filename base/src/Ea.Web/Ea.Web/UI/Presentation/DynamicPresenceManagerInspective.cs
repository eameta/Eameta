using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DynamicPresenceManagerInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            return DynamicPresenceManager.GetInstance(runningContext.Kernel).Inspect();
        }
    }
}
