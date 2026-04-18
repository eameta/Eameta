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
