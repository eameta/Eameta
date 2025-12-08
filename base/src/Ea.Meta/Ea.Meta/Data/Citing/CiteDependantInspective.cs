using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CiteDependantInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            return runningContext.Service<IBentityService>().Configurator.CiteDependants.Inspect();
        }
    }
}
