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
using System.Security.AccessControl;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Command;
using Ea.Expressive;
using Ea.Workflowing.Persistent;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 流程运行器
    /// </summary>
    public sealed class WorkflowRunner
    {
        private readonly WorkflowInstance workflowInstance;
        private readonly ExpressionContext expressionContext;
        private readonly ActivityRunner activityRunner;
        private readonly TransitionRunner transitionRunner;

        /// <summary>
        /// 流程运行器
        /// </summary>
        /// <param name="workflowInstance"></param>
        /// <param name="expressionContext"></param>
        /// <param name="notifier"></param>
        private WorkflowRunner(WorkflowInstance workflowInstance, ExpressionContext expressionContext, IWorkflowNotifier notifier)
        {
            this.workflowInstance = workflowInstance;
            this.expressionContext = expressionContext;
            Notifier = notifier;

            activityRunner = new ActivityRunner(this);
            transitionRunner = new TransitionRunner(this);
            Notifier = notifier;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflow"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        internal static ExpressionContext CreateExpressionContext(IRunningContext runningContext, Workflow workflow, DataKey dataKey)
        {
            ExpressionContext expressionContext = new ExpressionContext(null, workflow.ExpressionResource);
            if (!dataKey.IsEmpty)
            {
                expressionContext.VariableSources.Set(workflow.Data.GlobalName, Inquiry.Get(runningContext, dataKey));
            }
            return expressionContext;
        }

        #region 创建流程运行器

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instanceId"></param>
        /// <param name="loadFromIsland">从数据岛中加载</param>
        /// <returns></returns>
        public static WorkflowRunner Create(IRunningContext runningContext, Comb instanceId, bool loadFromIsland)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(instanceId), instanceId);
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);
            if (loadFromIsland)
            {
                DataIslandInquiry dataIslandInquiry = new DataIslandInquiry(runningContext);
                return CreateImpl(runningContext, dataIslandInquiry.Get(runningContext, new DataKey(bentitySpec.Bentity.Entity.Sn, instanceId)), true);
            }
            else
            {
                return CreateImpl(runningContext, Inquiry.Get(runningContext, new DataKey(bentitySpec.Bentity.Entity.Sn, instanceId)), false);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instanceData"></param>
        /// <param name="loadFromIsland"></param>
        /// <returns></returns>
        public static WorkflowRunner Create(IRunningContext runningContext, Edata instanceData, bool loadFromIsland)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(instanceData), instanceData);
            return CreateImpl(runningContext, instanceData, loadFromIsland);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="instanceData"></param>
        /// <param name="loadFromIsland"></param>
        /// <returns></returns>
        private static WorkflowRunner CreateImpl(IRunningContext runningContext, Edata instanceData, bool loadFromIsland)
        {
            WorkflowInstance workflowInstance = WorkflowPersistence.Load(runningContext, instanceData, loadFromIsland);
            ExpressionContext expressionContext = new ExpressionContext(null, workflowInstance.Workflow.ExpressionResource);
            if (!workflowInstance.DataKey.IsEmpty)
            {
                expressionContext.VariableSources.Set(workflowInstance.Workflow.Data.GlobalName, Inquiry.Get(runningContext, workflowInstance.DataKey));
            }
            IWorkflowNotifier notifier = new WorkflowNotifier();
            return new WorkflowRunner(workflowInstance, expressionContext, notifier);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        internal Workflow Workflow
        {
            get { return workflowInstance.Workflow; }
        }

        /// <summary>
        /// 
        /// </summary>
        public WorkflowInstance WorkflowInstance
        {
            get { return workflowInstance; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionContext ExpressionContext
        {
            get { return expressionContext; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal ActivityRunner ActivityRunner
        {
            get { return activityRunner; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal TransitionRunner TransitionRunner
        {
            get { return transitionRunner; }
        }

        /// <summary>
        /// 通知器
        /// </summary>
        internal IWorkflowNotifier Notifier
        {
            get;
        }

        #region 示例化

        /// <summary>
        /// 示例化，尝试运行整个流程，获取每个节点的审批人和抄送人
        /// </summary>
        /// <param name="runningContext"></param>
        public void Instantiate(IRunningContext runningContext)
        {
            WorkflowInstance.OnStart();

            ExpressionContext expressionContext = WorkflowInstance.CreateExpressionContext(runningContext);

            // 执行开始动作集
            if (!Workflow.StartActionSet.IsEmpty)
            {
                Workflow.StartActionSet.Execute(runningContext, expressionContext);
            }

            ActivityInstance startActivityInstance = ActivityRunner.CreateInstance(Workflow.StartActivity);
            ActivityRunner.Activate(runningContext, startActivityInstance, true);
        }

        #endregion

        /// <summary>
        /// 启动流程实例
        /// </summary>
        /// <param name="runningContext"></param>
        public void Start(IRunningContext runningContext)
        {
            WorkflowInstance.OnStart();

            // 发起流程：表单上的数据记录状态置为“审批中”
            SetDataRecordStatus(runningContext, DataRecordStatus.InApproval);

            ExpressionContext expressionContext = WorkflowInstance.CreateExpressionContext(runningContext);

            // 执行开始动作集
            if (!Workflow.StartActionSet.IsEmpty)
            {
                Workflow.StartActionSet.Execute(runningContext, expressionContext);
            }

            ActivityInstance startActivityInstance = ActivityRunner.CreateInstance(Workflow.StartActivity);
            ActivityRunner.Activate(runningContext, startActivityInstance, false);
        }

        /// <summary>
        /// 删除流程
        /// </summary>
        /// <param name="runningContext"></param>
        public void Delete(IRunningContext runningContext)
        {
            if (!Workflow.DeletingActionSet.IsEmpty)
            {
                Workflow.DeletingActionSet.Execute(runningContext, ExpressionContext);
            }
        }

        /// <summary>
        /// 即完成某节点的一个工作项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstanceId">活动实例标识</param>
        /// <param name="workItemId">工作项标识</param>
        /// <param name="isInstantiating"></param>
        public void CompleteWorkItem(IRunningContext runningContext, Comb activityInstanceId, Comb workItemId, bool isInstantiating)
        {
            ArgumentValidation.CheckEmpty(nameof(workItemId), workItemId);
            ActivityRunner.CompleteWorkItem(runningContext, activityInstanceId, workItemId, isInstantiating);
        }

        /// <summary>
        /// 激活节点实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstanceId"></param>
        /// <param name="isInstantiating"></param>
        public void Activate(IRunningContext runningContext, Comb activityInstanceId, bool isInstantiating)
        {
            ActivityInstance activityInstance = WorkflowInstance.Activities.Get(activityInstanceId);
            ActivityRunner.Activate(runningContext, activityInstance, isInstantiating);
        }

        /// <summary>
        /// 分派参与人
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="activityInstanceId"></param>
        /// <param name="note">备注</param>
        /// <param name="isInstantiating"></param>
        [Obsolete]
        public void Allocate(IRunningContext runningContext, Comb activityInstanceId, string note, bool isInstantiating)
        {
            ActivityInstance activityInstance = WorkflowInstance.Activities.Get(activityInstanceId);

            DataKey userKey = Principal.Current.Identity.UserKey;

            // 完成分派
            if (activityInstance.Assigners.TryGet(userKey, out ActivityAssigner assigner))
            {
                // 分派人本人完成
                assigner.CompletedAt = DateTimeUtil.Now();
                assigner.IsCompleted = true;
                assigner.Note = note;
            }
            else
            {
                // 其它人
                ActivityAssigner firstAssigner = activityInstance.Assigners.FirstOrDefault();
                if (firstAssigner != null)
                {
                    firstAssigner.CompletedAt = DateTimeUtil.Now();
                    firstAssigner.IsCompleted = true;
                    firstAssigner.Note = string.IsNullOrEmpty(note) ? "代分派" : note;
                }
            }

            ActivityRunner.Activate(runningContext, activityInstance, isInstantiating);
        }

        /// <summary>
        /// 计算流程状态
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isInstantiating"></param>
        internal void EvaluateStatus(IRunningContext runningContext, bool isInstantiating)
        {
            WorkflowInstance.EvaluateStatus();

            // 按流程实例状态回写表单上的数据记录状态（实例化预览时不写）
            if (!isInstantiating)
            {
                switch (WorkflowInstance.Status)
                {
                    case WorkflowInstanceStatus.Agreed:
                        SetDataRecordStatus(runningContext, DataRecordStatus.Approved);
                        break;
                    case WorkflowInstanceStatus.Refused:
                        SetDataRecordStatus(runningContext, DataRecordStatus.Rejected);
                        break;
                    case WorkflowInstanceStatus.Returned:
                        SetDataRecordStatus(runningContext, DataRecordStatus.Returned);
                        break;
                    case WorkflowInstanceStatus.Withdrawn:
                        SetDataRecordStatus(runningContext, DataRecordStatus.Withdrawn);
                        break;
                }
            }

            if (WorkflowInstance.Status == WorkflowInstanceStatus.Agreed)
            {
                // 执行批准动作
                ExecuteAgreeActionSet(runningContext, isInstantiating);
            }
            else if (WorkflowInstance.Status == WorkflowInstanceStatus.Refused)
            {
                // 执行拒绝动作
                ExecuteRefuseActionSet(runningContext, isInstantiating);
            }
        }

        /// <summary>
        /// 执行同意动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isInstantiating"></param>
        internal void ExecuteAgreeActionSet(IRunningContext runningContext, bool isInstantiating)
        {
            if (isInstantiating)
            {
                return;
            }

            if (!Workflow.AgreeActionSet.IsEmpty)
            {
                Workflow.AgreeActionSet.Execute(runningContext, expressionContext);
            }
            // 默认的同意动作：表单数据记录状态已在 EvaluateStatus 中统一写入
        }

        /// <summary>
        /// 执行拒绝动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isInstantiating"></param>
        internal void ExecuteRefuseActionSet(IRunningContext runningContext, bool isInstantiating)
        {
            if (isInstantiating)
            {
                return;
            }

            if (!Workflow.RefuseActionSet.IsEmpty)
            {
                Workflow.RefuseActionSet.Execute(runningContext, expressionContext);
            }
            // 默认的拒绝动作：表单数据记录状态已在 EvaluateStatus 中统一写入
        }

        /// <summary>
        /// 执行结束动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isInstantiating"></param>
        internal void ExecuteEndActionSet(IRunningContext runningContext, bool isInstantiating)
        {
            if (isInstantiating)
            {
                return;
            }

            if (!Workflow.EndActionSet.IsEmpty)
            {
                Workflow.EndActionSet.Execute(runningContext, expressionContext);
            }
        }

        /// <summary>
        /// 设置表单上的数据记录状态（没有 DataRecordStatus 字段时不写）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="status"></param>
        internal void SetDataRecordStatus(IRunningContext runningContext, DataRecordStatus status)
        {
            if (Workflow.DataRecordStatusBfield == null)
            {
                return;
            }

            ExecuteDataAction(runningContext, (rc, data) =>
            {
                data[Workflow.DataRecordStatusBfield.EntityFieldName] = status;
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="result"></param>
        internal void SetResult(IRunningContext runningContext, WorkflowInstanceResult result)
        {
            // 统一走数据记录状态写入，不再直接写旧的流程结果字段
            switch (result)
            {
                case WorkflowInstanceResult.Agree:
                    SetDataRecordStatus(runningContext, DataRecordStatus.Approved);
                    break;
                case WorkflowInstanceResult.Refuse:
                    SetDataRecordStatus(runningContext, DataRecordStatus.Rejected);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="action"></param>
        internal void ExecuteDataAction(IRunningContext runningContext, Action<IRunningContext, Edata> action)
        {
            Edata data = expressionContext.VariableSources.Get<Edata>(runningContext, Workflow.Data.GlobalName);
            action(runningContext, data);
            runningContext.Execute(EdataCommand.Wrap(runningContext, data));
        }
    }
}
