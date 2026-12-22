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
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Data.Validating;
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
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);

            // 禁止删除已被后续发起的流程实例引用（前实例）的实例，避免流程链断裂
            bool referenced = runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName)
                .Add(VariableExpression.Eq(bentitySpec.PreviousInstanceBfield.EntityFieldName, data.Id))
                .Exists();
            if (referenced)
            {
                throw new ValidatingException("该流程实例已被后续发起的流程实例引用，不能删除。");
            }

            WorkflowRunner workflowRunner = WorkflowRunner.Create(runningContext, data, true);
            workflowRunner.Delete(runningContext);
        }
    }
}
