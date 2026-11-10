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
using Ea.Data.Primitive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Persistent
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [ViewCreation(typeof(CombType))]
    [XmlSerializable]
    [GuidAttribute("c7b19603-d98f-4d26-86a7-b5a083a70850")] //0396b1c78fd9264d86a7b5a083a70850
    public sealed class ActivityBfield : AbstractCombBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
        {
            WorkflowActivityBentitySpec workflowActivityBentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);
            WorkflowWorkItemBentitySpec workflowParticipantBentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);

            Comb workflowId;
            if (Parent.EntityName == workflowActivityBentitySpec.EntityName)
            {
                workflowId = data.GetComb(workflowActivityBentitySpec.WorkflowIdBfield.EntityFieldName);
            }
            else
            {
                workflowId = data.GetComb(workflowParticipantBentitySpec.WorkflowIdBfield.EntityFieldName);
            }

            Workflow workflow = runningContext.Service<IWorkflowService>().Get(workflowId);
            return workflow.Activities.Get(data.GetComb(EntityFieldName)).DisplayName.Get(runningContext);
        }
    }
}
