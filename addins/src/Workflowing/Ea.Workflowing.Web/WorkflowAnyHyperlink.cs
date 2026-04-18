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
using Ea.Web;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 流程任意链接（根据不同情况进行不同跳转）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Entity)]
    [GuidAttribute("ed109103-3178-43f1-89d7-fe7e913413d2")] //039110ed7831f14389d7fe7e913413d2
    public sealed class WorkflowAnyHyperlink: AbstractHtmlA, IEntityControl, IDataControl
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            Edata data = DataContext.Get<Edata>(DataName);
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
            Comb workflowId = data.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName);
            Comb workflowInstanceId = data.Id;
            WorkflowInstanceStatus status = data.GetEnum<WorkflowInstanceStatus>(bentitySpec.StatusBfield.EntityFieldName);

            Href = UrlBuilder.Create<WorkflowInstanceDetail>(Kernel)
                .Add(WebParms.WORKFLOW, workflowId)
                .Add(WebParms.WORKFLOW_INSTANCE, workflowInstanceId)
                .ToAbsoluteUrl(RunningContext, Request);
            SetContent(GetString(UsualText.View));

            if (status == WorkflowInstanceStatus.Running || status == WorkflowInstanceStatus.Active || status == WorkflowInstanceStatus.Unallocated)
            {
                // 到活动处理页面
                WorkflowInstance workflowInstance = WorkflowPersistence.Get(RunningContext, data);
                ActivityWorkItem activityWorkItem = workflowInstance.GetActivedUnfiredWorkItem(Principal.Current.Identity.UserKey);
                if (activityWorkItem != null)
                {
                    Href = UrlBuilder.Create<ActivityInstanceProcess>(Kernel)
                        .Add(WebParms.WORKFLOW, workflowId)
                        .Add(WebParms.WORKFLOW_INSTANCE, workflowInstanceId)
                        .Add(WebParms.ACTIVITY, activityWorkItem.ActivityInstance.ActivityId)
                        .Add(WebParms.ACTIVITY_INSTANCE, activityWorkItem.ActivityInstance.Id)
                        .Add(WebParms.WORK_ITEM, activityWorkItem.Id)
                        .ToAbsoluteUrl(RunningContext, Request);
                    if (activityWorkItem is ActivityExecutor)
                    {
                        SetContent(GetString(WorkflowUsualText.ActivityExecute));
                    }
                    else if (activityWorkItem is ActivityCc)
                    {
                        SetContent(GetString(WorkflowUsualText.ActivityCc));
                    }
                    return;
                }
                else
                {
                    // 待分派
                    if (workflowInstance.Activities.FindUnallocated(Principal.Current.Identity.UserKey) != null)
                    {
                        SetContent(GetString(WorkflowUsualText.ActivityAllocate));
                    }
                }
            }
        }
    }
}
