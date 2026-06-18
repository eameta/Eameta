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

namespace Ea.Tasking;

/// <summary>
/// 
/// </summary>
internal sealed class TaskService : ITaskService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="task"></param>
    public void Create(IRunningContext runningContext, TaskInstance task)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(task), task);
        ArgumentValidation.CheckEmpty($"{nameof(task)}.{nameof(task.Id)}", task.Id);

        task.Status = TaskStatus.Created;

        TaskBentitySpec bentitySpec = BentitySpec.Get<TaskBentitySpec>(runningContext);
        Edata data = bentitySpec.Bentity.CreateNew(runningContext, task.Id);
        data[bentitySpec.CommentBfield.EntityFieldName] = task.Comment;
        data[bentitySpec.StatusBfield.EntityFieldName] = task.Status;
        data[bentitySpec.CreatedTimeBfield.EntityFieldName] = DateTime.UtcNow;
        if (task.Payload != null)
        {
            data[bentitySpec.PayloadBfield.EntityFieldName] = XmlUtil.Serialize(runningContext.Kernel, task.Payload);
        }

        runningContext.Transact(EdataAddCommand.Wrap(runningContext, data));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskId"></param>
    /// <returns></returns>
    public async Task<TaskInstance> GetAsync(IRunningContext runningContext, Comb taskId)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckEmpty(nameof(taskId), taskId);

        TaskBentitySpec bentitySpec = BentitySpec.Get<TaskBentitySpec>(runningContext);
        Edata data = await runningContext.Actuator<IDao>().LoadAsync(new DataKey(bentitySpec.Bentity.Entity.Sn, taskId));
        return new TaskInstance
        {
            Id = taskId,
            Comment = data.GetString(bentitySpec.CommentBfield.EntityFieldName),
            Status = data.GetEnum<TaskStatus>(bentitySpec.StatusBfield.EntityFieldName)
        };
    }
}
