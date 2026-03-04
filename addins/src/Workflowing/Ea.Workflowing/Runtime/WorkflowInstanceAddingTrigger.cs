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
    internal sealed class WorkflowInstanceAddingTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        public WorkflowInstanceAddingTrigger(WorkflowBentitySpec bentitySpec)
            : base(bentitySpec.Id.Xor(Comb.NewComb("0396a4a9aba26e45aa979c6b14f9db1d")), bentitySpec.EntityName, DataStatus.New, null, DataTriggerStage.Before)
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

            // 新增前处理，根据处理结果直接改变数据
            // 考虑如何在新增后处理连带数据
            WorkflowRunner workflowRunner = WorkflowRunner.Create(runningContext, data, true);
            workflowRunner.Start(runningContext);

            // 启动中对当前数据的影响应填入到当前数据中
            workflowRunner.WorkflowInstance.FillTo(runningContext, data);

            // 将Instance缓存到运行上下文中
            workflowRunner.WorkflowInstance.ToCache(runningContext);
        }
    }
}
