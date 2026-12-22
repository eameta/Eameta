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

            // 重复发起校验：同一表单数据在同一流程族（OriginalId）下默认只允许一条流程链
            Comb workflowId = data.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName);
            Comb workflowOriginalId = data.GetComb(bentitySpec.WorkflowOriginalIdBfield.EntityFieldName);
            if (workflowOriginalId.IsEmpty)
            {
                // 兼容未写入起源标识的旧数据，按当前版本标识判断
                workflowOriginalId = workflowId;
            }
            DataKey dataKey = data.GetDataKey(bentitySpec.DataBfield.EntityBicite);

            Comb previousInstanceId = Comb.Empty;
            bool hasInstance = false;
            if (!dataKey.IsEmpty)
            {
                hasInstance = bentitySpec.TryGetLatestInstance(runningContext, workflowOriginalId, dataKey, out previousInstanceId);
                if (hasInstance
                    && runningContext.Service<IWorkflowService>().TryGet(workflowId, out Workflow workflow)
                    && !workflow.AllowRepeatStart)
                {
                    throw new ValidatingException("该表单数据已发起过流程，流程定义不允许重复发起。");
                }
            }

            // 记录前一个流程实例（首次发起时为空），形成可追溯的流程链
            data[bentitySpec.PreviousInstanceBfield.EntityFieldName] = hasInstance ? previousInstanceId : Comb.Empty;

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
