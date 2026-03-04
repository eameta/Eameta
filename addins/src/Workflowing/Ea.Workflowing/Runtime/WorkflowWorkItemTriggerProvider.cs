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
    internal class WorkflowWorkItemTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            WorkflowWorkItemBentitySpec bentitySpec;
            if (!BentitySpec.TryGetValid<WorkflowWorkItemBentitySpec>(runningContext, out bentitySpec))
            {
                return triggers;
            }
            
            triggers.Add(new WorkflowWorkItemAddingTrigger(bentitySpec));
            triggers.Add(new WorkflowWorkItemAddedTrigger(bentitySpec));

            triggers.Add(new WorkflowWorkItemModifyingTrigger(bentitySpec));
            triggers.Add(new WorkflowWorkItemModifiedTrigger(bentitySpec));

            return triggers;
        }
    }
}
