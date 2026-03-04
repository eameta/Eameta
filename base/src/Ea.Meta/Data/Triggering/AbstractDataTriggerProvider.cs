using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDataTriggerProvider : IDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<IDataTrigger> IDataTriggerProvider.GetAll(IRunningContext runningContext)
        {
            return GetAll(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext);
    }
}
