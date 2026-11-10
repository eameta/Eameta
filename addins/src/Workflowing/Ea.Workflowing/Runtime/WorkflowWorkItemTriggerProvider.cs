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
