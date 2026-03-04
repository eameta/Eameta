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
    internal sealed class WorkflowInstanceAddedTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        public WorkflowInstanceAddedTrigger(WorkflowBentitySpec bentitySpec)
            : base(bentitySpec.Id.Xor(Comb.NewComb("0396a4d6a029d741a673bc5c8eab8fd3")), bentitySpec.EntityName, DataStatus.New, null, DataTriggerStage.After)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);
            if (data.GetInt32(bentitySpec.TriggerStartBfield.EntityFieldName) <= 0)
            {
                // 小于等于0时不触发
                return;
            }

            // 从运行上下文中获取Instance，然后保存
            WorkflowInstance workflowInstance = WorkflowInstance.GetCache(runningContext, data.Id);
            WorkflowPersistence.Save(runningContext, workflowInstance);
        }
    }
}
