using Ea.Data;
using Ea.Data.Triggering;
using Ea.Expressive;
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
    internal sealed class WorkflowInstanceDeletingTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        public WorkflowInstanceDeletingTrigger(WorkflowBentitySpec bentitySpec)
            : base(bentitySpec.Id.Xor(Comb.NewComb("03968f5ed3ecf64c9c0185f7ce173bd0")), bentitySpec.EntityName, DataStatus.Deleting, null, DataTriggerStage.Before)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            WorkflowRunner workflowRunner = WorkflowRunner.Create(runningContext, data, true);
            workflowRunner.Delete(runningContext);
        }
    }
}
