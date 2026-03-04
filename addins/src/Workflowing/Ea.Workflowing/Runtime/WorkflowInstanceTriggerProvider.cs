using Ea.Authorization;
using Ea.Data;
using Ea.Data.Triggering;
using Ea.Workflowing.Persistent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    internal class WorkflowInstanceTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            WorkflowBentitySpec bentitySpec;
            if (!BentitySpec.TryGetValid<WorkflowBentitySpec>(runningContext, out bentitySpec))
            {
                return triggers;
            }
            
            triggers.Add(new WorkflowInstanceDeletingTrigger(bentitySpec));
            triggers.Add(new WorkflowInstanceAddingTrigger(bentitySpec));
            triggers.Add(new WorkflowInstanceAddedTrigger(bentitySpec));

            return triggers;
        }
    }
}
