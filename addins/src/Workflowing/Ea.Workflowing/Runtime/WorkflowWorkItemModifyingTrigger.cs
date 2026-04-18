// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
    internal sealed class WorkflowWorkItemModifyingTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        public WorkflowWorkItemModifyingTrigger(WorkflowWorkItemBentitySpec bentitySpec)
            : base(bentitySpec.Id.Xor(Comb.NewComb("0396c1ef7542b6469e3f9a0fda9976cd")), bentitySpec.EntityName, DataStatus.Existing, BuildFieldBits(bentitySpec), DataTriggerStage.Before)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <returns></returns>
        private static EntityFieldBits BuildFieldBits(WorkflowWorkItemBentitySpec bentitySpec)
        {
            EntityFieldBits fieldBits = new EntityFieldBits(bentitySpec.Bentity.Entity);
            fieldBits.Set(bentitySpec.TriggerCompleteBfield.EntityField, true);
            return fieldBits;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);

            Comb workflowInstanceId = data.GetComb(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName);
            Comb activityInstanceId = data.GetComb(bentitySpec.ActivityInstanceBfield.EntitySicite.LocalIdFieldName);

            WorkflowRunner workflowRunner = WorkflowRunner.Create(runningContext, workflowInstanceId, true);
            workflowRunner.CompleteWorkItem(runningContext, activityInstanceId, data.Id, false);

            ActivityWorkItem workItem = workflowRunner.WorkflowInstance.Activities.Get(activityInstanceId).WorkItems.Get(data.Id);
            // 根据处理结果直接改变数据
            workItem.FillTo(runningContext, data);

            // 将Instance缓存到运行上下文中，在新增后处理连带数据
            workflowRunner.WorkflowInstance.ToCache(runningContext);
        }
    }
}
