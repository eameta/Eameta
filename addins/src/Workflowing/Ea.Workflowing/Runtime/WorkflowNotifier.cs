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
    internal sealed class WorkflowNotifier : IWorkflowNotifier
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="executor"></param>
        public void ToNextWorkItem(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityExecutor executor)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="activityInstance"></param>
        public void ToSponsorWhenActivityAgree(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance activityInstance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="activityInstance"></param>
        public void ToSponsorWhenActivityDone(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance activityInstance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="activityInstance"></param>
        public void ToSponsorWhenActivityRefuse(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance activityInstance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="completedActivityInstance"></param>
        /// <param name="executor"></param>
        public void ToWorkItemWhenPostCompleted(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance completedActivityInstance, ActivityExecutor executor)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="completedActivityInstance"></param>
        /// <param name="executor"></param>
        public void ToWorkItemWhenPreCompleted(IRunningContext runningContext, WorkflowInstance workflowInstance, ActivityInstance completedActivityInstance, ActivityExecutor executor)
        {
        }
    }
}
