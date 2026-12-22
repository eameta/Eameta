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
using Ea.Acting;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.SysTasking;

/// <summary>
/// 
/// </summary>
public static class SysTaskInstanceExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="taskInstance"></param>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public static async Task ExecuteAsync(this SysTaskInstance taskInstance, IRunningContext runningContext)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(taskInstance), taskInstance);

        if (!taskInstance.TaskType.IsEmpty)
        {
            // 任务类型非空：按处理器执行（预定义行为之外的内部任务）
            ISysTaskHandler handler = SysTaskHandlerManager.GetInstance(runningContext.Kernel).Get(taskInstance.TaskType);
            taskInstance.Payload ??= new PlainDictionary();
            await handler.ExecuteAsync(runningContext, taskInstance);
            return;
        }

        PredefinedBehavior predefinedBehavior = runningContext.Service<IPredefinedBehaviorService>().Get(taskInstance.BehaviorId);
        ExpressionContext expressionContext = new ExpressionContext(null, predefinedBehavior.ExpressionResource);
        // 装填初始数据
        taskInstance.Payload.AssignTo(runningContext, expressionContext);

        if (predefinedBehavior.IsAsync)
        {
            await predefinedBehavior.ExecuteAsync(runningContext, expressionContext);
        }
        else
        {
            predefinedBehavior.Execute(runningContext, expressionContext);
        }
    }

}
