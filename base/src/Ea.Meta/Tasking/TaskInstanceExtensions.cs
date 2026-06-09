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

namespace Ea.Tasking;

/// <summary>
/// 
/// </summary>
public static class TaskInstanceExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="taskInstance"></param>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public static async Task ExecuteAsync(this TaskInstance taskInstance, IRunningContext runningContext)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

        PredefinedActionSet predefinedActionSet = runningContext.Service<IPredefinedActionSetService>().Get(taskInstance.ActionSetId);
        ExpressionContext expressionContext = new ExpressionContext(null, predefinedActionSet.ExpressionResource);
        // 装填初始数据
        taskInstance.Payload.AssignTo(runningContext, expressionContext);

        if (predefinedActionSet.ActionSet.IsAsync)
        {
            await predefinedActionSet.ActionSet.ExecuteAsync(runningContext, expressionContext);
        }
        else
        {
            predefinedActionSet.ActionSet.Execute(runningContext, expressionContext);
        }
    }

}
