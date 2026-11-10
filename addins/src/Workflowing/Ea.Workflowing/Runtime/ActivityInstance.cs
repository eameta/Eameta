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
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Ea.Data;
using Ea.Data.Primitive;
using System.Xml.Linq;
using Ea.Expressive;
using Ea.Workflowing.Persistent;
using Ea.Xml;
using System.ComponentModel;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("43f47d03-d454-411e-b954-487e5beaf82a")] //037df44354d41e41b954487e5beaf82a
    public sealed class ActivityInstance
    {
        private ActivityExecutorCollection executors;
        private ActivityCcCollection ccs;
        private ActivityAssignerCollection assigners;
        private ActivityWorkItemCollection workItems;
        private readonly List<ActivityInstance> previousInstances = new List<ActivityInstance>();

        /// <summary>
        /// 
        /// </summary>
        internal ActivityInstance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        internal ActivityInstance(WorkflowActivityBentitySpec bentitySpec, Edata data)
        {
            Id = data.Id;
            ActivityId = data.GetComb(bentitySpec.ActivityIdBfield.EntityFieldName);
            RootActivityId = data.GetComb(bentitySpec.RootActivityIdBfield.EntityFieldName);
            Level = data.GetInt32(bentitySpec.LevelBfield.EntityFieldName);

            Status = data.GetEnum<ActivityInstanceStatus>(bentitySpec.StatusBfield.EntityFieldName);
            StatusDetail = data.GetString(bentitySpec.StatusDetailBfield.EntityFieldName);
            CreatingAt = data.GetDateTimeOffset(bentitySpec.CreatingAtBfield.EntityFieldName);
            StartingAt = data.GetDateTimeOffset(bentitySpec.StartingAtBfield.EntityFieldName);
            CompletedAt = data.GetDateTimeOffset(bentitySpec.CompletedAtBfield.EntityFieldName);
            SourceWorkItemId = data.GetComb(bentitySpec.SourceWorkItemBfield.EntitySicite.LocalIdFieldName);
            Note = data.GetString(bentitySpec.CommentBfield.EntityFieldName);
            PostInvoked = data.GetBoolean(bentitySpec.PostInvokedBfield.EntityFieldName);

            InstanceData = data;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Edata InstanceData
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ActivityId
        {
            get;
            set;
        }

        /// <summary>
        /// 根节点模型ID
        /// </summary>
        public Comb RootActivityId
        {
            get;
            set;
        }

        /// <summary>
        /// 加签层级
        /// </summary>
        public int Level
        {
            get;
            set;
        }

        /// <summary>
        /// 状态
        /// </summary>
        public ActivityInstanceStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// 状态补充
        /// </summary>
        public string StatusDetail
        {
            get;
            set;
        }

        /// <summary>
        /// 已发起后加签
        /// </summary>
        public bool PostInvoked
        {
            get;
            set;
        }

        /// <summary>
        /// 加入前驱节点实例
        /// </summary>
        /// <param name="previousId">节点实例Id</param>
        internal void AddPrevious(Comb previousId)
        {
            ActivityInstance previous = WorkflowInstance.Activities.Get(previousId);
            if (!previousInstances.Contains(previous))
            {
                previousInstances.Add(previous);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<ActivityInstance> PreviousInstances
        {
            get => previousInstances.AsReadOnly();
        }

        /// <summary>
        /// 状态是否为结束类状态
        /// </summary>
        /// <returns></returns>
        public bool IsEnd()
        {
            return Status == ActivityInstanceStatus.Agree
                || Status == ActivityInstanceStatus.Refuse
                || Status == ActivityInstanceStatus.Done
                || Status == ActivityInstanceStatus.Withdrawn;
        }

        /// <summary>
        /// 节点创建时间
        /// </summary>
        public DateTimeOffset CreatingAt
        {
            get;
            set;
        } = DateTimeOffsetType.High.MinValue;

        /// <summary>
        /// 节点开始时间
        /// </summary>
        public DateTimeOffset StartingAt
        {
            get;
            set;
        } = DateTimeOffsetType.High.MinValue;

        /// <summary>
        /// 节点完成时间
        /// </summary>
        public DateTimeOffset CompletedAt
        {
            get;
            set;
        } = DateTimeOffsetType.High.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        public Comb SourceWorkItemId
        {
            get;
            set;
        }

        /// <summary>
        /// 处理人集合（不同类型节点，处理人的含义不同：审批人（审批节点）、办理人（办理节点））
        /// </summary>
        public ActivityExecutorCollection Executors
        {
            get => executors ??= new(this, nameof(Executors));
        }

        /// <summary>
        /// 抄送人集合
        /// </summary>
        public ActivityCcCollection Ccs
        {
            get => ccs ??= new(this, nameof(Ccs));
        }

        /// <summary>
        /// 分派人集合
        /// </summary>
        [Obsolete]
        public ActivityAssignerCollection Assigners
        {
            get => assigners ??= new(this, nameof(Assigners));
        }

        /// <summary>
        /// 工作项集合
        /// </summary>
        public ActivityWorkItemCollection WorkItems
        {
            get => workItems ??= new(this);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Activity Activity
        {
            get;
            internal set;
        }

        /// <summary>
        /// 根节点模型
        /// </summary>
        [XmlIgnore]
        public ManualActivity RootActivity
        {
            get;
            internal set;
        }

        /// <summary>
        /// 是否允许前加签
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsPermitPreManualActivity(IRunningContext runningContext)
        {
            if (Activity is ManualActivity manualActivity)
            {
                return manualActivity.GetPreLevelLimit(runningContext) > Level;
            }
            else if (RootActivity != null)
            {
                return RootActivity.GetPreLevelLimit(runningContext) > Level;
            }
            else
            {
                throw new ArgumentException("根节点模型为空，数据异常！");
            }
        }

        /// <summary>
        /// 是否允许后加签
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsPermitPostManualActivity(IRunningContext runningContext)
        {
            if (Activity is ManualActivity manualActivity)
            {
                return manualActivity.GetPostLevelLimit(runningContext) > Level;
            }
            else if (RootActivity != null)
            {
                return RootActivity.GetPostLevelLimit(runningContext) > Level;
            }
            else
            {
                throw new ArgumentException("根节点模型为空，数据异常！");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public WorkflowInstance WorkflowInstance
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Note
        {
            get;
            set;
        }

        /// <summary>
        /// 激活流程实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="isInstantiating">示例化运行</param>
        public void Activate(IRunningContext runningContext, WorkflowRunner workflowRunner, bool isInstantiating)
        {
            // 避免重复激活
            if (Status >= ActivityInstanceStatus.Active)
            {
                return;
            }

            Activity activity = workflowRunner.Workflow.Activities.Get(ActivityId);
            activity.Activate(runningContext, workflowRunner, this, isInstantiating);
        }

        /// <summary>
        /// 活动实例激活时调用
        /// </summary>
        public void OnActive()
        {
            // 存在待分派和挂起的情况
            if (!DateTimeOffsetType.High.IsActual(StartingAt))
            {
                StartingAt = DateTimeOffset.Now;
            }
            Status = ActivityInstanceStatus.Active;
            StatusDetail = null;
        }

        /// <summary>
        /// 活动实例通过时调用
        /// </summary>
        public void OnAgree()
        {
            CompletedAt = DateTimeOffset.Now;
            Status = ActivityInstanceStatus.Agree;
            StatusDetail = null;
        }

        /// <summary>
        /// 活动实例拒绝时调用
        /// </summary>
        public void OnRefuse()
        {
            CompletedAt = DateTimeOffset.Now;
            Status = ActivityInstanceStatus.Refuse;
            StatusDetail = null;
        }

        /// <summary>
        /// 活动实例结束时调用
        /// </summary>
        public void OnComplete()
        {
            CompletedAt = DateTimeOffset.Now;
            Status = ActivityInstanceStatus.Done;
            StatusDetail = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionContext CreateExpressionContext(IRunningContext runningContext)
        {
            ExpressionContext expressionContext = new ExpressionContext(WorkflowInstance.CreateExpressionContext(runningContext), Activity.ExpressionResource);
            Activity.ProcessExpressionContext(runningContext, this, expressionContext);
            return expressionContext;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void FillTo(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            if (InstanceData != null)
            {
                data.SetValues(InstanceData);
            }

            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);

            data[bentitySpec.ActivityIdBfield.EntityFieldName] = ActivityId;
            data[bentitySpec.ActivityNameBfield.EntityFieldName] = Activity.DisplayName.Get(runningContext);
            data[bentitySpec.ActivityTypeBfield.EntityFieldName] = Activity.Type;
            data[bentitySpec.RootActivityIdBfield.EntityFieldName] = RootActivityId;
            data[bentitySpec.LevelBfield.EntityFieldName] = Level;

            data[bentitySpec.StatusBfield.EntityFieldName] = Status;
            data[bentitySpec.StatusDetailBfield.EntityFieldName] = StatusDetail;
            data[bentitySpec.CreatingAtBfield.EntityFieldName] = CreatingAt;
            data[bentitySpec.StartingAtBfield.EntityFieldName] = StartingAt;
            data[bentitySpec.CompletedAtBfield.EntityFieldName] = CompletedAt;
            if (DateTimeOffsetType.High.IsActual(StartingAt) && DateTimeOffsetType.High.IsActual(CompletedAt))
            {
                data[bentitySpec.TimeconsumingBfield.EntityFieldName] = Convert.ToInt32(Math.Round((CompletedAt - StartingAt).TotalSeconds));
            }
            data[bentitySpec.SourceWorkItemBfield.EntitySicite.LocalIdFieldName] = SourceWorkItemId;
            data[bentitySpec.CommentBfield.EntityFieldName] = Note;
            data[bentitySpec.PostInvokedBfield.EntityFieldName] = PostInvoked;

            data[bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = WorkflowInstance.Id;
            data[bentitySpec.WorkflowIdBfield.EntityFieldName] = WorkflowInstance.WorkflowId;
            data[bentitySpec.OrdinalBfield.EntityFieldName] = WorkflowInstance.Activities.IndexOf(this);
        }
    }
}
