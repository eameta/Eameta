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
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ActivityRunner
    {
        private readonly WorkflowRunner workflowRunner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="workflowRunner"></param>
        internal ActivityRunner(WorkflowRunner workflowRunner)
        {
            this.workflowRunner = workflowRunner;
        }

        /// <summary>
        /// 
        /// </summary>
        private Workflow Workflow
        {
            get { return workflowRunner.Workflow; }
        }

        /// <summary>
        /// 
        /// </summary>
        private WorkflowRunner WorkflowRunner
        {
            get { return workflowRunner; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IWorkflowNotifier Notifier
        {
            get => workflowRunner.Notifier;
        }

        /// <summary>
        /// 
        /// </summary>
        private WorkflowInstance WorkflowInstance
        {
            get { return workflowRunner.WorkflowInstance; }
        }

        /// <summary>
        /// 
        /// </summary>
        private TransitionRunner TransitionRunner
        {
            get { return WorkflowRunner.TransitionRunner; }
        }

        /// <summary>
        /// 确保目标活动实例生成，并尝试激活该活动实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transition"></param>
        /// <param name="fromActivityInstance"></param>
        /// <param name="isInstantiating"></param>
        public void EnsureToInstance(IRunningContext runningContext, Transition transition, ActivityInstance fromActivityInstance, bool isInstantiating)
        {
            ActivityInstance toActivityInstance = GetOrCreateInstance(transition.ToActivity);

            // 登记前驱活动实例
            if(fromActivityInstance != null)
            {
                toActivityInstance.AddPrevious(fromActivityInstance.Id);
            }

            TransitionRunner.TryActivate(runningContext, toActivityInstance, transition, isInstantiating);
        }

        /// <summary>
        /// 获取或创建指定活动对应的实例，优先查找并返回已创建的未激活活动实例，否则创建新的活动实例
        /// </summary>
        /// <param name="activity"></param>
        /// <returns></returns>
        private ActivityInstance GetOrCreateInstance(Activity activity)
        {
            foreach(ActivityInstance existedActivityInstance in WorkflowInstance.Activities)
            {
                if (existedActivityInstance.ActivityId == activity.Id && existedActivityInstance.Status == ActivityInstanceStatus.Inactive)
                {
                    return existedActivityInstance;
                }
            }

            return CreateInstance(activity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="activity"></param>
        /// <returns></returns>
        public ActivityInstance CreateInstance(Activity activity)
        {
            ActivityInstance activityInstance = new ActivityInstance();
            activityInstance.Id = Comb.NewComb();
            activityInstance.ActivityId = activity.Id;
            activityInstance.Activity = activity;
            activityInstance.CreatingAt = DateTimeUtil.Now();
            WorkflowInstance.Activities.Add(activityInstance);
            return activityInstance;
        }

        /// <summary>
        /// 激活指定的活动实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstance"></param>
        /// <param name="isInstantiating">示例化运行</param>
        public void Activate(IRunningContext runningContext, ActivityInstance activityInstance, bool isInstantiating)
        {
            activityInstance.Activate(runningContext, WorkflowRunner, isInstantiating);
            EvaluateEnd(runningContext, activityInstance, isInstantiating);
        }

        /// <summary>
        /// 计算活动实例结束状态
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstance"></param>
        /// <param name="isInstantiating"></param>
        public void EvaluateEnd(IRunningContext runningContext, ActivityInstance activityInstance, bool isInstantiating)
        {
            if (!activityInstance.IsEnd())
            {
                return;
            }

            if (!activityInstance.PostInvoked)
            {
                // 检查是否有已建立好的后加签活动实例
            }

            if (activityInstance.Activity is PreManualActivity preManualActivity)
            {
                // 前加签

                // 找到发起前加签的节点实例和工作项
                ActivityInstance previous = activityInstance.PreviousInstances.First();
                ActivityExecutor activityExecutor = previous.Executors.Get(activityInstance.SourceWorkItemId);
                // 重新激活
                activityExecutor.IsActive = true;
                // 通知前加签的发起人
                Notifier.ToWorkItemWhenPreCompleted(runningContext, WorkflowInstance, activityInstance, activityExecutor);
            }
            else if (activityInstance.Activity is AbstractPrePostManualActivity postManualActivity)
            {
                // 后加签

                // 找到发起后加签的节点实例
                ActivityInstance previous = activityInstance.PreviousInstances.First();
                previous.CompletedAt = DateTimeUtil.Now();
                // 通知后加签的所有发起人
                foreach(ActivityExecutor activityExecutor in previous.Executors)
                {
                    Notifier.ToWorkItemWhenPostCompleted(runningContext, WorkflowInstance, activityInstance, activityExecutor);
                }
                EvaluateEnd(runningContext, previous, isInstantiating);
            }
            else
            {
                // 普通审批节点

                TransitionRunner.EvaluateEfferents(runningContext, activityInstance, isInstantiating);
                WorkflowRunner.EvaluateStatus(runningContext, isInstantiating);
            }
        }

        /// <summary>
        /// 执行指定实例上的指定工作项（本方法仅用于人工活动）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstanceId"></param>
        /// <param name="workItemId"></param>
        /// <param name="isInstantiating"></param>
        public void CompleteWorkItem(IRunningContext runningContext, Comb activityInstanceId, Comb workItemId, bool isInstantiating)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(activityInstanceId), activityInstanceId);
            ArgumentValidation.CheckEmpty(nameof(workItemId), workItemId);

            ActivityInstance instance = WorkflowInstance.Activities.Get(activityInstanceId);
            Activity activity = instance.Activity;

            // 必须是激活状态
            if (instance.Status != ActivityInstanceStatus.Active)
            {
                throw new WorkflowException("节点实例为非激活状态，不允许执行。");
            }

            ActivityExecutor activityExecutor = instance.Executors.Get(workItemId);

            // 触发工作项
            if (!activityExecutor.IsActive)
            {
                throw new WorkflowException("工作项实例未激活，不允许执行。");
            }
            activityExecutor.Fire();

            ManualActivity manualActivity = activity as ManualActivity;
            AbstractManualActivity manualActivityInterface = activity as AbstractManualActivity;

            if (manualActivity != null)
            {
                // 调用工作项执行后方法
                manualActivity.AfterWorkItemComplete(runningContext, activityExecutor, isInstantiating);

                // 记录日志

                // 执行对应的结果动作集
                manualActivity.ExecuteResultActionSet(runningContext, activityExecutor, isInstantiating);
            }

            // 计算当前活动实例的状态，如果状态为已完成，则继续进行到下一步
            if (Evaluate(runningContext, instance, isInstantiating))
            {
                // 发送消息给流程发起者
                // 可侦听流程状态变化

                // 失效全部没有完成的工作项
                instance.Executors.InvalidAllUncompleted("节点被其他审批人结束");
                EvaluateEnd(runningContext, instance, isInstantiating);
            }
            else
            {
                // 发送消息给流程发起者
                // 同上，侦听节点状态变化
                if (manualActivityInterface != null)
                {
                    manualActivityInterface.ContinueNextWorkItem(runningContext, WorkflowRunner, activityExecutor, isInstantiating);
                }
            }
        }

        /// <summary>
        /// 尝试引发活动实例的执行，并返回活动实例的状态
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating">是否示例化</param>
        /// <returns>是否结束</returns>
        private bool Evaluate(IRunningContext runningContext, ActivityInstance instance, bool isInstantiating)
        {
            Activity activity = Workflow.Activities.Get(instance.ActivityId);
            activity.Execute(runningContext, WorkflowRunner, instance, isInstantiating);
            return instance.IsEnd();
        }
    }
}
