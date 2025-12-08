using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 动作基类
    /// </summary>
    public abstract class Act : IAct
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IAct.Execute(IRunningContext runningContext)
        {
            Execute(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected abstract void Execute(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IAct.Precheck(IRunningContext runningContext)
        {
            Precheck(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Precheck(IRunningContext runningContext)
        {
        }
    }
}
