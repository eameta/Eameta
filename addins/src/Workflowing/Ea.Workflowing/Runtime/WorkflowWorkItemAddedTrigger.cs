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
    internal sealed class WorkflowWorkItemAddedTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        public WorkflowWorkItemAddedTrigger(WorkflowWorkItemBentitySpec bentitySpec)
            : base(bentitySpec.Id.Xor(Comb.NewComb("0396c1ebc361e6428c89fd9eaa6632b9")), bentitySpec.EntityName, DataStatus.New, null, DataTriggerStage.After)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);
            if (data.GetInt32(bentitySpec.TriggerCompleteBfield.EntityFieldName) <= 0)
            {
                // 新增非完成状态工作项时不触发
                return;
            }

            // 从运行上下文中获取Instance，然后保存
            Comb workflowInstanceId = data.GetComb(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName);
            if (WorkflowInstance.TryGetCache(runningContext, workflowInstanceId, out WorkflowInstance workflowInstance))
            {
                WorkflowPersistence.Save(runningContext, workflowInstance);
            }
        }
    }
}
