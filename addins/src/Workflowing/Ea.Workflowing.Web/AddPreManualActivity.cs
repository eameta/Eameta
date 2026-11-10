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
using Ea.Web;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 发起前加签
    /// </summary>
    [QueryString(WebParms.WORK_ITEM, typeof(Comb), true)]
    [GuidAttribute("fd929603-39e2-4ef1-a3a0-11e5e18006f0")] //039692fde239f14ea3a011e5e18006f0
    internal sealed class AddPreManualActivity : AbstractMultipleSelectParticipants
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void PreRender()
        {
            base.PreRender();

            ActivityInstance activityInstance = DataContext.Get<ActivityInstance>();
            PageSubtitle = $"发起节点：{activityInstance.Activity.DisplayName.Get(RunningContext)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="personKeys"></param>
        protected override void OnSubmit(DataKey[] personKeys)
        {
            if (personKeys.Length >= 100)
            {
                throw new ArgumentException($"人数上限为99人，当前为{personKeys.Length}人。");
            }

            ActivityInstance activityInstance = DataContext.Get<ActivityInstance>();
            WorkflowActivityBentitySpec activityBentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(RunningContext);
            WorkflowActivityPreviousBentitySpec previousBentitySpec = BentitySpec.Get<WorkflowActivityPreviousBentitySpec>(RunningContext);
            WorkflowWorkItemBentitySpec workItemBentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(RunningContext);

            Collect();
            Edata preData = DataContext.Get<Edata>();

            using (ITransactionalRunningContext trc = RunningContext.BeginTransaction("发起前加签"))
            {
                // 新增前加签
                PreManualActivity preManualActivity = activityInstance.WorkflowInstance.Workflow.Activities.PreManualActivity;
                preData[activityBentitySpec.WorkflowIdBfield.EntityFieldName] = activityInstance.WorkflowInstance.WorkflowId;
                preData[activityBentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = activityInstance.WorkflowInstance.Id;
                preData[activityBentitySpec.ActivityIdBfield.EntityFieldName] = preManualActivity.Id;
                preData[activityBentitySpec.ActivityNameBfield.EntityFieldName] = preManualActivity.DisplayName.Get(RunningContext);
                // 传递根节点模型
                if (activityInstance.Activity is ManualActivity rootActivity)
                {
                    // 当前是根节点
                    preData[activityBentitySpec.RootActivityIdBfield.EntityFieldName] = rootActivity.Id;
                    preData[activityBentitySpec.LevelBfield.EntityFieldName] = 1;
                }
                else
                {
                    // 当前是加签节点
                    preData[activityBentitySpec.RootActivityIdBfield.EntityFieldName] = activityInstance.RootActivityId;
                    preData[activityBentitySpec.LevelBfield.EntityFieldName] = activityInstance.Level + 1;
                }

                preData[activityBentitySpec.CreatingAtBfield.EntityFieldName] = DateTimeUtil.Now();
                preData[activityBentitySpec.SourceWorkItemBfield.EntitySicite.LocalIdFieldName] = QueryString.Get<Comb>(WebParms.WORK_ITEM);
                EdataAddCommand.Execute(trc, preData);

                // 前驱节点
                Edata previousData = previousBentitySpec.Bentity.CreateNew(RunningContext, Comb.NewComb());
                previousData[previousBentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = activityInstance.WorkflowInstance.Id;
                previousData[previousBentitySpec.CurrentBfield.EntitySicite.LocalIdFieldName] = preData.Id;
                previousData[previousBentitySpec.PreviousBfield.EntitySicite.LocalIdFieldName] = activityInstance.Id;
                EdataAddCommand.Execute(trc, previousData);

                // 工作项
                foreach (DataKey personKey in personKeys)
                {
                    Edata executorData = workItemBentitySpec.Bentity.CreateNew(RunningContext, Comb.NewComb());
                    executorData[workItemBentitySpec.WorkflowIdBfield.EntityFieldName] = activityInstance.WorkflowInstance.WorkflowId;
                    executorData[workItemBentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = activityInstance.WorkflowInstance.Id;
                    executorData[workItemBentitySpec.ActivityIdBfield.EntityFieldName] = preManualActivity.Id;
                    executorData[workItemBentitySpec.ActivityInstanceBfield.EntitySicite.LocalIdFieldName] = preData.Id;
                    executorData[workItemBentitySpec.TypeBfield.EntityFieldName] = ActivityWorkItemType.Executor;
                    executorData.SetDataKey(workItemBentitySpec.UserBfield.EntityBicite, personKey);
                    EdataAddCommand.Execute(trc, executorData);
                }

                // 激活前加签节点
                WorkflowRunner workflowRunner = WorkflowRunner.Create(trc, activityInstance.WorkflowInstance.Id, false);
                workflowRunner.Activate(trc, preData.Id, false);
                WorkflowPersistence.Save(trc, workflowRunner.WorkflowInstance);

                trc.CommitTransaction();
            }
        }
    }
}
