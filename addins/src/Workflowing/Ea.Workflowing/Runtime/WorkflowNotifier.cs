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
