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

using Ea.Workflowing.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    public interface IWorkflowNotifier
    {
        /// <summary>
        /// 通知下一个审批人进行审批
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance">工作流实例</param>
        /// <param name="executor">审批人</param>
        void ToNextWorkItem(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityExecutor executor);

        /// <summary>
        /// 当审批人发起的前加签完成后，通知该审批人继续进行审批
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance">工作流实例</param>
        /// <param name="completedActivityInstance">已完成的前加签节点实例</param>
        /// <param name="executor">审批人</param>
        void ToWorkItemWhenPreCompleted(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance completedActivityInstance, ActivityExecutor executor);

        /// <summary>
        /// 当审批人发起的后加签完成后，通知发起后加签的审批人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance">工作流实例</param>
        /// <param name="completedActivityInstance">已完成的后加签节点实例</param>
        /// <param name="executor">审批人</param>
        void ToWorkItemWhenPostCompleted(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance completedActivityInstance, ActivityExecutor executor);

        /// <summary>
        /// 当节点通过时通知流程发起者
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="activityInstance"></param>
        void ToSponsorWhenActivityAgree(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance activityInstance);

        /// <summary>
        /// 当节点拒绝时通知流程发起者
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="activityInstance"></param>
        void ToSponsorWhenActivityRefuse(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance activityInstance);

        /// <summary>
        /// 当节点处理时通知流程发起者
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="activityInstance"></param>
        void ToSponsorWhenActivityDone(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance activityInstance);

    }
}
