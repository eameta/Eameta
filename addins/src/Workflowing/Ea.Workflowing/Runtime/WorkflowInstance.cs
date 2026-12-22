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
using Ea.Expressive;
using Ea.Workflowing.Persistent;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 流程实例
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("44f47d03-e418-4c8e-994b-079b407b718d")] //037df44418e48e4c994b079b407b718d
    public sealed class WorkflowInstance
    {
        private ActivityInstanceCollection activities;

        /// <summary>
        /// 
        /// </summary>
        public WorkflowInstance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        internal WorkflowInstance(WorkflowBentitySpec bentitySpec, Edata data)
        {
            Id = data.Id;
            RunningNumber = data.GetInt64(bentitySpec.RunningNumberBfield.EntityFieldName);
            WorkflowId = data.GetComb(bentitySpec.WorkflowIdBfield.EntityFieldName);
            DataKey = data.GetDataKey(bentitySpec.DataBfield.EntityBicite);
            PreviousInstanceId = data.GetComb(bentitySpec.PreviousInstanceBfield.EntityFieldName);
            Subject = data.GetString(bentitySpec.SubjectBfield.EntityFieldName);
            Sponsor = data.GetDataKey(bentitySpec.SponsorBfield.EntityBicite);
            SponsorName = data.GetString(bentitySpec.SponsorNameBfield.EntityFieldName);
            Status = data.GetEnum<WorkflowInstanceStatus>(bentitySpec.StatusBfield.EntityFieldName);
            StatusDescription = data.GetString(bentitySpec.StatusDetailBfield.EntityFieldName);
            StartingAt = data.GetDateTimeOffset(bentitySpec.StartingAtBfield.EntityFieldName);
            CompletedAt = data.GetDateTimeOffset(bentitySpec.CompletedAtBfield.EntityFieldName);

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
        public Comb WorkflowId
        {
            get;
            set;
        }

        /// <summary>
        /// 状态
        /// </summary>
        public WorkflowInstanceStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDescription
        {
            get;
            set;
        }

        /// <summary>
        /// 结果
        /// </summary>
        public WorkflowInstanceResult Result
        {
            get;
            set;
        }

        /// <summary>
        /// 是否结束
        /// </summary>
        public bool Completed
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ActivityInstanceCollection Activities
        {
            get { return activities ??= new ActivityInstanceCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Workflow Workflow
        {
            get;
            internal set;
        }

        /// <summary>
        /// 流水号（方便记忆）
        /// </summary>
        [XmlIgnore]
        public long RunningNumber
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Subject
        {
            get;
            set;
        }

        /// <summary>
        /// 表单数据标识
        /// </summary>
        public DataKey DataKey
        {
            get;
            set;
        }

        /// <summary>
        /// 前一个流程实例（同一表单数据、同一流程族的上一次发起）
        /// </summary>
        public Comb PreviousInstanceId
        {
            get;
            set;
        } = Comb.Empty;

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset StartingAt
        {
            get;
            set;
        } = DateTimeOffsetType.High.MinValue;

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset CompletedAt
        {
            get;
            set;
        } = DateTimeOffsetType.High.MaxValue;

        /// <summary>
        /// 发起人
        /// </summary>
        public DataKey Sponsor
        {
            get;
            set;
        }

        /// <summary>
        /// 发起人名
        /// </summary>
        public string SponsorName
        {
            get;
            set;
        }

        /// <summary>
        /// 管理员
        /// </summary>
        public List<DataKey> Admins
        {
            get;
        } = new List<DataKey>();

        #region 流程实例状态回调 

        /// <summary>
        /// 当流程实例开始执行时调用 
        /// </summary>
        internal void OnStart()
        {
            Status = WorkflowInstanceStatus.Running;
            StatusDescription = null;
            StartingAt = DateTimeOffset.Now;
        }

        /// <summary>
        /// 当流程实例通过时调用
        /// </summary>
        internal void OnAgree()
        {
            Status = WorkflowInstanceStatus.Agreed;
            StatusDescription = null;
            Completed = true;
            CompletedAt = DateTimeOffset.Now;
        }

        /// <summary>
        /// 当流程实例通过时调用
        /// </summary>
        internal void OnRefuse()
        {
            Status = WorkflowInstanceStatus.Refused;
            StatusDescription = null;
            Completed = true;
            CompletedAt = DateTimeOffset.Now;
        }

        /// <summary>
        /// 执行流程任务
        /// </summary>
        internal void OnActive()
        {
            Status = WorkflowInstanceStatus.Active;
            StatusDescription = null;
        }

        /// <summary>
        /// 完成流程任务的执行
        /// </summary>
        internal void OnFinishActivity()
        {
            Status = WorkflowInstanceStatus.Running;
            StatusDescription = null;
        }

        /// <summary>
        /// 评估流程状态
        /// </summary>
        public void EvaluateStatus()
        {
            int total = 0, overdue = 0, additional = 0, forwarded = 0, active = 0, unallocated = 0, agreed = 0, completed = 0;
            foreach (ActivityInstance activityInstace in Activities)
            {
                total++;
                switch (activityInstace.Status)
                {
                    // 发起人主动撤销（做法是设置发起节点状态为撤销）
                    case ActivityInstanceStatus.Withdrawn:
                        Status = WorkflowInstanceStatus.Withdrawn;
                        StatusDescription = activityInstace.StatusDetail;
                        return;

                    // 优先拒绝，有一个节点拒绝则流程拒绝
                    case ActivityInstanceStatus.Refuse:
                        Status = WorkflowInstanceStatus.Refused;
                        StatusDescription = activityInstace.Note;
                        return;

                    // 退回
                    case ActivityInstanceStatus.Returned:
                        Status = WorkflowInstanceStatus.Returned;
                        StatusDescription = null;
                        return;

                    // 逾期
                    case ActivityInstanceStatus.Overdue:
                        overdue++;
                        active++;
                        continue;

                    // 前加签、后加签
                    case ActivityInstanceStatus.Pre:
                    case ActivityInstanceStatus.Post:
                        additional++;
                        active++;
                        continue;

                    // 已转交
                    case ActivityInstanceStatus.Forwarded:
                        forwarded++;
                        active++;
                        continue;

                    // 活动（逾期、前后加签、已转交都属于活动）
                    case ActivityInstanceStatus.Active:
                        active++;
                        continue;

                    // 同意
                    case ActivityInstanceStatus.Agree:
                        agreed++;
                        continue;

                    // 待分派
                    case ActivityInstanceStatus.Unallocated:
                        unallocated++;
                        continue;

                    // 完成（办理节点）
                    case ActivityInstanceStatus.Done:
                        completed++;
                        break;
                }
            }

            if (unallocated > 0)
            {
                // 待分派
                Status = WorkflowInstanceStatus.Unallocated;
                StatusDescription = null;
                return;
            }

            if (overdue > 0)
            {
                // 逾期
                Status = WorkflowInstanceStatus.Overdue;
                StatusDescription = null;
                return;
            }

            if (additional > 0)
            {
                // 加签
                Status = WorkflowInstanceStatus.Additional;
                StatusDescription = null;
                return;
            }

            if (forwarded > 0)
            {
                // 已转交
                Status = WorkflowInstanceStatus.Forwarded;
                StatusDescription = null;
                return;
            }

            // 全部同意+完成
            if ((agreed + completed) == total)
            {
                OnAgree();
            }
            else
            {
                // 没有完成，还是保持运行
                Status = WorkflowInstanceStatus.Running;
                StatusDescription = null;
            }
        }

        #endregion

        /// <summary>
        /// 获取未处理的已激活工作项（按处理>抄送的顺序依次获取，多个时返回第一个，找不到时返回空）
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public ActivityWorkItem GetActivedUnfiredWorkItem(DataKey userKey)
        {
            foreach (ActivityInstance activityInstance in activities)
            {
                if (activityInstance.Status != ActivityInstanceStatus.Active)
                {
                    continue;
                }

                // 处理
                ActivityExecutor executor;
                if (activityInstance.Executors.TryGet(userKey, out executor))
                {
                    if (!executor.IsCompleted && executor.IsActive)
                    {
                        return executor;
                    }
                }

                // 抄送
                ActivityCc cc;
                if (activityInstance.Ccs.TryGet(userKey, out cc))
                {
                    if (!cc.IsCompleted && cc.IsActive)
                    {
                        return cc;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionContext CreateExpressionContext(IRunningContext runningContext)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, Workflow.ExpressionResource);
            if (InstanceData != null)
            {
                expressionContext.VariableSources.Set(Workflow.InstanceData.GlobalName, InstanceData);
            }
            if (!DataKey.IsEmpty)
            {
                expressionContext.VariableSources.Set(Workflow.Data.GlobalName, Inquiry.Get(runningContext, DataKey));
            }

            expressionContext.Parameters.Set(Workflow.StartingAt.GlobalName, StartingAt);
            expressionContext.Parameters.Set(Workflow.CompletedAt.GlobalName, CompletedAt);
            expressionContext.Parameters.Set(Workflow.Sponsor.GlobalName, Sponsor);
            expressionContext.Parameters.Set(Workflow.Subject.GlobalName, Subject);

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

            data.SetValues(InstanceData);

            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);

            data[bentitySpec.WorkflowIdBfield.EntityFieldName] = WorkflowId;
            data[bentitySpec.WorkflowNameBfield.EntityFieldName] = Workflow.DisplayName.Get(runningContext);
            data[bentitySpec.WorkflowOriginalIdBfield.EntityFieldName] = Workflow.OriginalId;
            data.SetDataKey(bentitySpec.DataBfield.EntityBicite, DataKey);
            data[bentitySpec.PreviousInstanceBfield.EntityFieldName] = PreviousInstanceId;
            data[bentitySpec.CompletedAtBfield.EntityFieldName] = CompletedAt;
            data.SetDataKey(bentitySpec.SponsorBfield.EntityBicite, Sponsor);
            data[bentitySpec.SponsorNameBfield.EntityFieldName] = SponsorName;
            data[bentitySpec.SubjectBfield.EntityFieldName] = Subject;
            data[bentitySpec.StartingAtBfield.EntityFieldName] = StartingAt;
            data[bentitySpec.StatusBfield.EntityFieldName] = Status;
            data[bentitySpec.StatusDetailBfield.EntityFieldName] = StatusDescription;
        }

        #region 缓存

        /// <summary>
        /// 缓存到上下文
        /// </summary>
        /// <param name="runningContext"></param>
        public void ToCache(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            runningContext.SetObject(BuildCacheKey(Id), this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static WorkflowInstance GetCache(IRunningContext runningContext, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            object value = runningContext.GetObject(BuildCacheKey(id));
            if (value != null)
            {
                return (WorkflowInstance)value;
            }

            throw new CodeException($"找不到键值为{id}的流程实例。");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="workflowInstance"></param>
        /// <returns></returns>
        public static bool TryGetCache(IRunningContext runningContext, Comb id, out WorkflowInstance workflowInstance)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            object value = runningContext.GetObject(BuildCacheKey(id));
            if (value != null)
            {
                workflowInstance = (WorkflowInstance)value;
                return true;
            }

            workflowInstance = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private static string BuildCacheKey(Comb id)
        {
            return $"{nameof(WorkflowInstance)}-{id}";
        }

        #endregion
    }
}
