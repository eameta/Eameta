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
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Workflowing.Runtime;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Workflowing.Persistent
{
    /// <summary>
    /// 
    /// </summary>
    public static class WorkflowPersistence
    {
        #region 保存流程实例

        /// <summary>
        /// 保存流程实例
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        public static void Save(IRunningContext runningContext, WorkflowInstance workflowInstance)
        {
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);

            Edata data;
            if (!Inquiry.TryGet(runningContext, bentitySpec.Bentity.EntityName, workflowInstance.Id, out data))
            {
                data = bentitySpec.Bentity.CreateNew(runningContext, workflowInstance.Id);
            }

            workflowInstance.FillTo(runningContext, data);

            EdataCommand.Execute(runningContext, data);

            // 节点
            SaveActivities(runningContext, workflowInstance);
            // 前驱节点
            SavePrevious(runningContext, workflowInstance);
            // 工作项
            SaveParticipants(runningContext, workflowInstance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        private static void SaveActivities(IRunningContext runningContext, WorkflowInstance workflowInstance)
        {
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);

            EdataTable exists = new(bentitySpec.Bentity.Entity);
            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName)
                .Add(bentitySpec.WorkflowInstanceBfield.EntitySicite.BuildEq(null, null, workflowInstance.Id));
            exists.AddRange(Inquiry.List(criteria, null));

            EdataTable news = new(bentitySpec.Bentity.Entity);
            foreach(ActivityInstance activityInstance in workflowInstance.Activities)
            {
                Edata data = bentitySpec.Bentity.CreateNew(runningContext, activityInstance.Id);
                activityInstance.FillTo(runningContext, data);
                news.Add(data);
            }

            new EdataTableDiffer(exists).Diff(runningContext, news);
            foreach (Edata data in exists)
            {
                EdataCommand.Execute(runningContext, data);
            }
        }

        /// <summary>
        /// 保存前驱节点
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        private static void SavePrevious(IRunningContext runningContext, WorkflowInstance workflowInstance)
        {
            WorkflowActivityPreviousBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityPreviousBentitySpec>(runningContext);

            EdataTable exists = new(bentitySpec.Bentity.Entity);
            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName)
                .Add(bentitySpec.WorkflowInstanceBfield.EntitySicite.BuildEq(null, null, workflowInstance.Id));
            exists.AddRange(Inquiry.List(criteria, null));

            EdataTable news = new(bentitySpec.Bentity.Entity);
            foreach (ActivityInstance activityInstance in workflowInstance.Activities)
            {
                foreach(ActivityInstance previous in activityInstance.PreviousInstances)
                {
                    Edata data = bentitySpec.Bentity.CreateNew(runningContext);
                    data[bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = workflowInstance.Id;
                    data[bentitySpec.CurrentBfield.EntitySicite.LocalIdFieldName] = activityInstance.Id;
                    data[bentitySpec.PreviousBfield.EntitySicite.LocalIdFieldName] = previous.Id;
                    news.Add(data);
                }
            }

            List<EntityField> fields = new() { bentitySpec.CurrentBfield.EntitySicite.LocalIdField, bentitySpec.PreviousBfield.EntitySicite.LocalIdField };
            new EdataTableDiffer(exists).Diff(runningContext, news, fields);
            foreach (Edata data in exists)
            {
                EdataCommand.Execute(runningContext, data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        private static void SaveParticipants(IRunningContext runningContext, WorkflowInstance workflowInstance)
        {
            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);

            EdataTable exists = new(bentitySpec.Bentity.Entity);
            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName)
                .Add(bentitySpec.WorkflowInstanceBfield.EntitySicite.BuildEq(null, null, workflowInstance.Id));
            exists.AddRange(Inquiry.List(criteria, null));

            EdataTable news = new(bentitySpec.Bentity.Entity);
            foreach(ActivityInstance activityInstance in workflowInstance.Activities)
            {
                AddExecutors(runningContext, bentitySpec, news, activityInstance, activityInstance.Executors);
                AddCcs(runningContext, bentitySpec, news, activityInstance, activityInstance.Ccs);
            }

            new EdataTableDiffer(exists).Diff(runningContext, news);
            foreach (Edata data in exists)
            {
                EdataCommand.Execute(runningContext, data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="dt"></param>
        /// <param name="executors"></param>
        private static void AddExecutors(IRunningContext runningContext, WorkflowWorkItemBentitySpec bentitySpec, EdataTable dt, ActivityInstance activityInstance, ActivityExecutorCollection executors)
        {
            foreach (ActivityExecutor executor in executors)
            {
                Edata data = CreateWorkItem(runningContext, bentitySpec, activityInstance, executor);
                dt.Add(data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="dt"></param>
        /// <param name="activityInstance"></param>
        /// <param name="ccs"></param>
        private static void AddCcs(IRunningContext runningContext, WorkflowWorkItemBentitySpec bentitySpec, EdataTable dt, ActivityInstance activityInstance, ActivityCcCollection ccs)
        {
            foreach (ActivityCc cc in ccs)
            {
                Edata data = CreateWorkItem(runningContext, bentitySpec, activityInstance, cc);
                dt.Add(data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="activityInstance"></param>
        /// <param name="workItem"></param>
        /// <returns></returns>
        private static Edata CreateWorkItem(IRunningContext runningContext, WorkflowWorkItemBentitySpec bentitySpec, ActivityInstance activityInstance, ActivityWorkItem workItem)
        {
            Edata data = bentitySpec.Bentity.CreateNew(runningContext, workItem.Id);
            workItem.FillTo(runningContext, data);
            return data;
        }

        #endregion

        #region 获取流程实例

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static WorkflowInstance Get(IRunningContext runningContext, Comb id)
        {
            return Load(runningContext, Inquiry.Get(runningContext, BentitySpec.Get<WorkflowBentitySpec>(runningContext).EntityName, id), false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static WorkflowInstance Get(IRunningContext runningContext, Edata data)
        {
            return Load(runningContext, data, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="loadFromIsland"></param>
        /// <returns></returns>
        internal static WorkflowInstance Load(IRunningContext runningContext, Edata data, bool loadFromIsland)
        {
            WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(runningContext);

            DataIslandInquiry inquiry = loadFromIsland ? new DataIslandInquiry(runningContext) : null;

            WorkflowInstance workflowInstance = new WorkflowInstance(bentitySpec, data);

            if (runningContext.Service<IWorkflowService>().TryGet(workflowInstance.WorkflowId, out Workflow workflow))
            {
                workflowInstance.Workflow = workflow;
            }

            LoadActivities(runningContext, workflowInstance, inquiry);
            LoadAllPrevious(runningContext, workflowInstance, inquiry);
            LoadWorkItems(runningContext, workflowInstance, inquiry);

            return workflowInstance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="inquiry"></param>
        private static void LoadActivities(IRunningContext runningContext, WorkflowInstance workflowInstance, DataIslandInquiry inquiry)
        {
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(runningContext);

            ICollection<Edata> dataList;
            if (inquiry != null)
            {
                JoinSequence joinSequence = bentitySpec.WorkflowInstanceBfield.EntitySicite.CreateNegativeJoinSegment().ToSequence();
                dataList = inquiry.GetJoinings(runningContext, workflowInstance.InstanceData.DataKey, joinSequence);
            }
            else
            {
                dataList = runningContext.Actuator<IDao>()
                                .CreateCriteria(bentitySpec.EntityName)
                                .Add(VariableExpression.Eq(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName, workflowInstance.Id))
                                .AddOrder(Order.Asc(bentitySpec.OrdinalBfield.EntityFieldName))
                                .List();
            }

            foreach(Edata data in dataList)
            {
                ActivityInstance activityInstance = new ActivityInstance(bentitySpec, data);

                if (workflowInstance.Workflow != null)
                {
                    if (workflowInstance.Workflow.Activities.TryGet(activityInstance.ActivityId, out Activity activity))
                    {
                        activityInstance.Activity = activity;
                    }

                    if (!activityInstance.RootActivityId.IsEmpty)
                    {
                        if (workflowInstance.Workflow.Activities.TryGet(activityInstance.RootActivityId, out Activity rootActivity))
                        {
                            activityInstance.RootActivity = (ManualActivity)rootActivity;
                        }
                    }
                }

                workflowInstance.Activities.Add(activityInstance);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="inquiry"></param>
        private static void LoadAllPrevious(IRunningContext runningContext, WorkflowInstance workflowInstance, DataIslandInquiry inquiry)
        {
            WorkflowActivityPreviousBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityPreviousBentitySpec>(runningContext);

            ICollection<Edata> dataList;
            if (inquiry != null)
            {
                JoinSequence joinSequence = bentitySpec.WorkflowInstanceBfield.EntitySicite.CreateNegativeJoinSegment().ToSequence();
                dataList = inquiry.GetJoinings(runningContext, workflowInstance.InstanceData.DataKey, joinSequence);
            }
            else
            {
                dataList = runningContext.Actuator<IDao>()
                                .CreateCriteria(bentitySpec.EntityName)
                                .Add(VariableExpression.Eq(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName, workflowInstance.Id))
                                .List();
            }

            foreach (Edata data in dataList)
            {
                Comb currentId = data.GetComb(bentitySpec.CurrentBfield.EntitySicite.LocalIdFieldName);
                ActivityInstance activityInstance = workflowInstance.Activities.Get(currentId);
                activityInstance.AddPrevious(data.GetComb(bentitySpec.PreviousBfield.EntitySicite.LocalIdFieldName));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowInstance"></param>
        /// <param name="inquiry"></param>
        private static void LoadWorkItems(IRunningContext runningContext, WorkflowInstance workflowInstance, DataIslandInquiry inquiry)
        {
            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);

            ICollection<Edata> dataList;
            if (inquiry != null)
            {
                JoinSequence joinSequence = bentitySpec.WorkflowInstanceBfield.EntitySicite.CreateNegativeJoinSegment().ToSequence();
                dataList = inquiry.GetJoinings(runningContext, workflowInstance.InstanceData.DataKey, joinSequence);
                List<Edata> list = dataList.ToList();
                list.Sort((data1, data2) => Comparer<int>.Default.Compare(data1.GetInt32(bentitySpec.OrdinalBfield.EntityFieldName), data2.GetInt32(bentitySpec.OrdinalBfield.EntityFieldName)));
                dataList = list;
            }
            else
            {
                dataList = runningContext.Actuator<IDao>()
                            .CreateCriteria(bentitySpec.EntityName)
                            .Add(VariableExpression.Eq(bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName, workflowInstance.Id))
                            .AddOrder(Order.Asc(bentitySpec.OrdinalBfield.EntityFieldName))
                            .List();
            }

            foreach (Edata data in dataList)
            {
                Comb activityInstanceId = data.GetComb(bentitySpec.ActivityInstanceBfield.EntitySicite.LocalIdFieldName);
                ActivityInstance activityInstance = workflowInstance.Activities.Get(activityInstanceId);
                LoadWorkItem(runningContext, bentitySpec, data, activityInstance);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        /// <param name="activityInstance"></param>
        /// <returns></returns>
        private static ActivityWorkItem LoadWorkItem(IRunningContext runningContext, WorkflowWorkItemBentitySpec bentitySpec, Edata data, ActivityInstance activityInstance)
        {
            switch (data.GetEnum<ActivityWorkItemType>(bentitySpec.TypeBfield.EntityFieldName))
            {
                case ActivityWorkItemType.Executor:
                    ActivityExecutor activityExecutor = new ActivityExecutor();
                    LoadWorkItemProperties(bentitySpec, data, activityExecutor);
                    activityInstance.Executors.Add(activityExecutor);
                    return activityExecutor;

                case ActivityWorkItemType.Cc:
                    ActivityCc activityCc = new ActivityCc();
                    LoadWorkItemProperties(bentitySpec, data, activityCc);
                    activityInstance.Ccs.Add(activityCc);
                    return activityCc;

                case ActivityWorkItemType.Assigner:
                    ActivityAssigner activityAssigner = new ActivityAssigner();
                    LoadWorkItemProperties(bentitySpec, data, activityAssigner);
                    activityInstance.Assigners.Add(activityAssigner);
                    return activityAssigner;

                default:
                    return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        /// <param name="workItem"></param>
        private static void LoadWorkItemProperties(WorkflowWorkItemBentitySpec bentitySpec, Edata data, ActivityWorkItem workItem)
        {
            workItem.Load(bentitySpec, data);
        }

        #endregion
    }
}
