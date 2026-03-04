using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ScriptResourceInspective: IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            return ScriptResourceManager.GetInstance(runningContext).Inspect(runningContext);
        }
    }
}
