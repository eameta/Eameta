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

using Ea.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Tasking;

/// <summary>
/// 
/// </summary>
internal sealed class TaskCommand : AbstractCommand
{
    private readonly Comb taskId;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="taskId"></param>
    public TaskCommand(Comb taskId)
    {
        this.taskId = taskId;
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void Execute()
    {
        Task.Run(() =>
        {
            using (IRunningContext rc = Kernel.CreateRunningContext())
            {
                new TaskExecutor(rc).ExecuteAsync(rc, taskId);
            }
        });
    }
}
