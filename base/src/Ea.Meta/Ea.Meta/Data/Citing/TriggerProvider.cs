using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Triggering;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class TriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            foreach(BentityDependant dependant in runningContext.Service<IBentityService>().Configurator.CiteDependants.Dependants)
            {
                if (dependant.Requirements.BreakCount > 0)
                {
                    triggers.Add(new DependantBreakTrigger(dependant));
                }
                if (dependant.Requirements.CascadingCount > 0)
                {
                    triggers.Add(new DependantDeleteTrigger(dependant));
                }
            }

            return triggers;
        }
    }
}
