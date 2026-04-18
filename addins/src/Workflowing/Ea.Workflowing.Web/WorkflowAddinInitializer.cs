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
using Ea.Data.Graphic;
using Ea.Data.Operational;
using Ea.Web.Authentication;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI.Presentation;
using Ea.Workflowing.Persistent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class WorkflowAddinInitializer : IWorkflowAddinInitializer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IWorkflowAddinInitializer.Initialize(IRunningContext runningContext)
        {
            WorkflowBentitySpec workflowBentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);

            // 新增操作
            AddOperation workflowAddOperation = BentityOperation.NullSafeGetDefault<AddOperation>(runningContext, workflowBentitySpec.EntityName);
            if (workflowAddOperation != null)
            {
                // 发起流程页面
                CreateWorkflowInstanceResponderExtension cwire = (CreateWorkflowInstanceResponderExtension)Responder.Get<CreateWorkflowInstance>(runningContext).GetExtension(runningContext);
                Presence.CreatePresence(runningContext, cwire.Responder.Key, typeof(CreateWorkflowInstancePresenceProvider), null);
            }

            QueryOperation workflowQueryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, workflowBentitySpec.EntityName);
            if (workflowQueryOperation != null)
            {
                // 详情页面
                WorkflowInstanceDetailResponderExtension widre = (WorkflowInstanceDetailResponderExtension)Responder.Get<WorkflowInstanceDetail>(runningContext).GetExtension(runningContext); ;
                Presence.CreatePresence(runningContext, widre.Responder.Key, typeof(WorkflowInstanceDetailPresenceProvider), null);

                // 处理页面
                ActivityInstanceProcessResponderExtension aipre = (ActivityInstanceProcessResponderExtension)Responder.Get<ActivityInstanceProcess>(runningContext).GetExtension(runningContext); ;
                Presence.CreatePresence(runningContext, widre.Responder.Key, typeof(ActivityInstanceProcessPresenceProvider), null);
            }
        }
    }
}
