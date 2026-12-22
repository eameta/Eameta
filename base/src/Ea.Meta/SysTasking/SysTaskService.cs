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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.SysTasking;

/// <summary>
/// 
/// </summary>
[Service(typeof(ISysTaskService), typeof(IBentityService))]
internal sealed class SysTaskService : AbstractService, ISysTaskService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="task"></param>
    public void Create(IRunningContext runningContext, SysTaskInstance task)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(task), task);
        ArgumentValidation.CheckEmpty($"{nameof(task)}.{nameof(task.Id)}", task.Id);
        if (task.BehaviorId.IsEmpty && task.TaskType.IsEmpty)
        {
            throw new CodeException("系统任务必须指定预定义行为或任务类型。");
        }

        // 保留调用方设置的状态；默认 0 即 Created。
        DateTimeOffset nextRunTime = task.NextRunTime == default ? DateTimeOffset.UtcNow : task.NextRunTime;

        SysTaskBentitySpec bentitySpec = BentitySpec.Get<SysTaskBentitySpec>(runningContext);
        Edata data = bentitySpec.Bentity.CreateNew(runningContext, task.Id);
        if (!task.BehaviorId.IsEmpty)
        {
            data[bentitySpec.BehaviorBfield.EntityFieldName] = task.BehaviorId;
        }
        if (!task.TaskType.IsEmpty)
        {
            data[bentitySpec.TypeBfield.EntityFieldName] = task.TaskType;
        }
        data.SetDataKey(bentitySpec.UserBfield.EntityBicite, task.UserKey);
        data[bentitySpec.StatusBfield.EntityFieldName] = task.Status;
        data[bentitySpec.MaxRetryCountBfield.EntityFieldName] = task.MaxRetryCount;
        data[bentitySpec.CreatedTimeBfield.EntityFieldName] = DateTimeOffset.UtcNow;
        data[bentitySpec.NextRunTimeBfield.EntityFieldName] = nextRunTime;
        if (task.Payload != null)
        {
            data[bentitySpec.PayloadBfield.EntityFieldName] = XmlUtil.Serialize(runningContext.Kernel, task.Payload);
        }
        data[bentitySpec.CommentBfield.EntityFieldName] = task.Comment;

        runningContext.Transact(EdataAddCommand.Wrap(runningContext, data));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskId"></param>
    /// <returns></returns>
    public async Task<SysTaskInstance> GetAsync(IRunningContext runningContext, Comb taskId)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckEmpty(nameof(taskId), taskId);

        SysTaskBentitySpec bentitySpec = BentitySpec.Get<SysTaskBentitySpec>(runningContext);
        Edata data = await runningContext.Actuator<IDao>().LoadAsync(new DataKey(bentitySpec.Bentity.Entity.Sn, taskId));
        return new SysTaskInstance
        {
            Id = taskId,
            BehaviorId = data.GetComb(bentitySpec.BehaviorBfield.EntityFieldName),
            TaskType = data.GetComb(bentitySpec.TypeBfield.EntityFieldName),
            UserKey = data.GetDataKey(bentitySpec.UserBfield.EntityBicite),
            Status = data.GetEnum<SysTaskStatus>(bentitySpec.StatusBfield.EntityFieldName),
            Payload = XmlUtil.Deserialize<PlainDictionary>(runningContext.Kernel, data.GetString(bentitySpec.PayloadBfield.EntityFieldName)),
            MaxRetryCount = data.GetInt32(bentitySpec.MaxRetryCountBfield.EntityFieldName),
            RetryCount = data.GetInt32(bentitySpec.RetryCountBfield.EntityFieldName),
            CreatedTime = data.GetDateTimeOffset(bentitySpec.CreatedTimeBfield.EntityFieldName),
            NextRunTime = data.GetDateTimeOffset(bentitySpec.NextRunTimeBfield.EntityFieldName),
            LockTime = data.GetDateTimeOffset(bentitySpec.LockTimeBfield.EntityFieldName),
            HeartbeatTime = data.GetDateTimeOffset(bentitySpec.HeartbeatTimeBfield.EntityFieldName),
            FinishTime = data.GetDateTimeOffset(bentitySpec.FinishTimeBfield.EntityFieldName),
            ErrorMsg = data.GetString(bentitySpec.ErrorMsgBfield.EntityFieldName),
            Comment = data.GetString(bentitySpec.CommentBfield.EntityFieldName)
        };
    }
}
