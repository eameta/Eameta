using System;
using System.Collections.Generic;
using System.Text;
using Ea.Collections;
using Ea.Data.Triggering;

namespace Ea.Data.Computing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityComputingTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            AddOnlyCollection<IDataTrigger> triggers = new AddOnlyCollection<IDataTrigger>();
            foreach (BentityComputing bentityComputing in runningContext.Service<IBentityComputingService>().All)
            {
                bentityComputing.AddTriggersInternal(runningContext, triggers);
            }
            return triggers;
        }
    }
}
