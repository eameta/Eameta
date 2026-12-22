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
using Ea.Globalization;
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
    /// 流程数据链接（按情况发起流程、处理流程或查看流程，都没有时隐藏）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Entity)]
    [GuidAttribute("f4bd8903-f564-4b93-b5d2-076c0c43cae3")] //0389bdf464f5934bb5d2076c0c43cae3
    public sealed class WorkflowDataHyperlink: AbstractHtmlA, IEntityControl, IDataControl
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
            if (data == null || data.DataKey.IsEmpty)
            {
                // 没有可关联的数据标识，无法发起/处理/查看流程
                Visible = false;
                return;
            }

            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
            IList<Edata> instances = bentitySpec.GetInstances(RunningContext, data.DataKey);

            if (instances.Count > 0)
            {
                // 优先级一：处理（当前用户有工作项或待分派）
                if (WorkflowInstanceUtil.TryGetProcessing(RunningContext, instances, out Edata processData, out ActivityWorkItem workItem, out bool unallocated))
                {
                    Comb workflowId = processData.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName);
                    Comb workflowInstanceId = processData.Id;

                    if (workItem != null)
                    {
                        Href = UrlBuilder.Create<ActivityInstanceProcess>(Kernel)
                            .Add(WebParms.WORKFLOW, workflowId)
                            .Add(WebParms.WORKFLOW_INSTANCE, workflowInstanceId)
                            .Add(WebParms.ACTIVITY, workItem.ActivityInstance.ActivityId)
                            .Add(WebParms.ACTIVITY_INSTANCE, workItem.ActivityInstance.Id)
                            .Add(WebParms.WORK_ITEM, workItem.Id)
                            .ToAbsoluteUrl(RunningContext, Request);
                        if (workItem is ActivityCc)
                        {
                            SetContent(string.Format(GetString(WorkflowUsualText.ActivityCc0), workItem.ActivityInstance.WorkflowInstance.RunningNumber));
                        }
                        else
                        {
                            SetContent(string.Format(GetString(WorkflowUsualText.ActivityExecute0), workItem.ActivityInstance.WorkflowInstance.RunningNumber));
                        }
                    }
                    else
                    {
                        // 待分派：进入流程查看页面处理
                        Href = UrlBuilder.Create<WorkflowInstanceDetail>(Kernel)
                            .Add(WebParms.WORKFLOW, workflowId)
                            .Add(WebParms.WORKFLOW_INSTANCE, workflowInstanceId)
                            .ToAbsoluteUrl(RunningContext, Request);
                        SetContent(string.Format(GetString(WorkflowUsualText.ActivityAllocate0), processData.GetInt64(bentitySpec.RunningNumberBfield.EntityFieldName)));
                    }

                    return;
                }

                // 优先级二：查看（取最近一条实例）
                Edata latest = instances[0];
                Comb latestWorkflowId = latest.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName);
                Href = UrlBuilder.Create<WorkflowInstanceDetail>(Kernel)
                    .Add(WebParms.WORKFLOW, latestWorkflowId)
                    .Add(WebParms.WORKFLOW_INSTANCE, latest.Id)
                    .ToAbsoluteUrl(RunningContext, Request);
                long runningNumber = latest.GetInt64(bentitySpec.RunningNumberBfield.EntityFieldName);
                WorkflowInstanceStatus status = latest.GetEnum<WorkflowInstanceStatus>(bentitySpec.StatusBfield.EntityFieldName);
                SetContent(string.Format(GetString(WorkflowUsualText.ViewWorkflow0_1), runningNumber, GetString(status)));
                return;
            }

            // 优先级三：发起（仅当没有任何实例时）
            Workflow satisfied = null;
            bool more = false;
            foreach(Workflow workflow in Service<IWorkflowService>().GetAll(WorkflowPublishingStatus.Released))
            {
                if (!bentitySpec.CanStart(RunningContext, workflow, data))
                {
                    continue;
                }

                if (satisfied == null)
                {
                    satisfied = workflow;
                }
                else
                {
                    more = true;
                    break;
                }
            }

            if (more)
            {
                // 多个流程符合条件，进入选择页面
                Href = UrlBuilder.Create<CreateWorkflowInstanceSelect>(Kernel)
                    .Add(WebParms.DATA_KEY, data.DataKey)
                    .ToAbsoluteUrl(RunningContext, Request);
                SetContent(GetString(WorkflowUsualText.CreateWorkflow));
                return;
            }

            if (satisfied != null)
            {
                // 仅有一个符合
                Href = UrlBuilder.Create<CreateWorkflowInstance>(Kernel)
                    .Add(WebParms.WORKFLOW, satisfied.Id)
                    .Add(WebParms.DATA_KEY, data.DataKey)
                    .ToAbsoluteUrl(RunningContext, Request);
                SetContent(GetString(WorkflowUsualText.CreateWorkflow));
                return;
            }

            // 都不能处理、查看或发起
            Visible = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetContent(new TypeText(typeof(WorkflowDataHyperlink)));
        }
    }
}
