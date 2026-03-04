using Ea.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CallContextInspective : IInspective
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            return CallContext.Inspect();
        }
    }
}
