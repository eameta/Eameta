using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext);
    }
}
