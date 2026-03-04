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
    internal sealed class ActivityInstanceModifiedTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        public ActivityInstanceModifiedTrigger(WorkflowActivityBentitySpec bentitySpec)
            : base(bentitySpec.Id.Xor(Comb.NewComb("039ceac29aee9c40b6ca53261a5a65aa")), bentitySpec.EntityName, DataStatus.Existing, BuildFieldBits(bentitySpec), DataTriggerStage.After)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <returns></returns>
        private static EntityFieldBits BuildFieldBits(WorkflowActivityBentitySpec bentitySpec)
        {
            EntityFieldBits fieldBits = new EntityFieldBits(bentitySpec.Bentity.Entity);
            fieldBits.Set(bentitySpec.TriggerActivateBfield.EntityField, true);
            return fieldBits;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);

            // 从运行上下文中获取Instance，然后保存
            Comb workflowInstanceId = data.GetComb(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName);
            if (WorkflowInstance.TryGetCache(runningContext, workflowInstanceId, out WorkflowInstance workflowInstance))
            {
                WorkflowPersistence.Save(runningContext, workflowInstance);
            }
        }
    }
}
