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
    [GuidAttribute("6aff9c03-7e33-4eba-9ba0-65a8b8e764ec")] //039cff6a337eba4e9ba065a8b8e764ec
    internal sealed class AddPostManualActivity : AbstractMultipleSelectParticipants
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
            Edata postData = DataContext.Get<Edata>();

            using (ITransactionalRunningContext trc = RunningContext.BeginTransaction("发起前加签"))
            {
                // 新增后加签
                AbstractPrePostManualActivity preManualActivity = activityInstance.WorkflowInstance.Workflow.Activities.PostManualActivity;
                postData[activityBentitySpec.WorkflowIdBfield.EntityFieldName] = activityInstance.WorkflowInstance.WorkflowId;
                postData[activityBentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = activityInstance.WorkflowInstance.Id;
                postData[activityBentitySpec.ActivityIdBfield.EntityFieldName] = preManualActivity.Id;
                postData[activityBentitySpec.ActivityNameBfield.EntityFieldName] = preManualActivity.DisplayName.Get(RunningContext);
                // 传递根节点模型
                if (activityInstance.Activity is ManualActivity rootActivity)
                {
                    // 当前是根节点
                    postData[activityBentitySpec.RootActivityIdBfield.EntityFieldName] = rootActivity.Id;
                    postData[activityBentitySpec.LevelBfield.EntityFieldName] = 1;
                }
                else
                {
                    // 当前是加签节点
                    postData[activityBentitySpec.RootActivityIdBfield.EntityFieldName] = activityInstance.RootActivityId;
                    postData[activityBentitySpec.LevelBfield.EntityFieldName] = activityInstance.Level + 1;
                }

                postData[activityBentitySpec.CreatingAtBfield.EntityFieldName] = DateTimeUtil.Now();
                // 发起后加签的工作项
                postData[activityBentitySpec.SourceWorkItemBfield.EntitySicite.LocalIdFieldName] = QueryString.Get<Comb>(WebParms.WORK_ITEM);
                EdataAddCommand.Execute(trc, postData);

                // 前驱节点
                Edata previousData = previousBentitySpec.Bentity.CreateNew(RunningContext, Comb.NewComb());
                previousData[previousBentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = activityInstance.WorkflowInstance.Id;
                previousData[previousBentitySpec.CurrentBfield.EntitySicite.LocalIdFieldName] = postData.Id;
                previousData[previousBentitySpec.PreviousBfield.EntitySicite.LocalIdFieldName] = activityInstance.Id;
                EdataAddCommand.Execute(trc, previousData);

                // 工作项
                foreach (DataKey personKey in personKeys)
                {
                    Edata executorData = workItemBentitySpec.Bentity.CreateNew(RunningContext, Comb.NewComb());
                    executorData[workItemBentitySpec.WorkflowIdBfield.EntityFieldName] = activityInstance.WorkflowInstance.WorkflowId;
                    executorData[workItemBentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = activityInstance.WorkflowInstance.Id;
                    executorData[workItemBentitySpec.ActivityIdBfield.EntityFieldName] = preManualActivity.Id;
                    executorData[workItemBentitySpec.ActivityInstanceBfield.EntitySicite.LocalIdFieldName] = postData.Id;
                    executorData[workItemBentitySpec.TypeBfield.EntityFieldName] = ActivityWorkItemType.Executor;
                    executorData.SetDataKey(workItemBentitySpec.UserBfield.EntityBicite, personKey);
                    EdataAddCommand.Execute(trc, executorData);
                }

                // 不用激活后加签节点
                WorkflowRunner workflowRunner = WorkflowRunner.Create(trc, activityInstance.WorkflowInstance.Id, false);
                WorkflowPersistence.Save(trc, workflowRunner.WorkflowInstance);

                trc.CommitTransaction();
            }
        }
    }
}
