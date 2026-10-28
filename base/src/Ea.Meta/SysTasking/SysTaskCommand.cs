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
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.SysTasking;

/// <summary>
/// 
/// </summary>
internal sealed class SysTaskCommand : AbstractCommand
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private readonly Comb taskId;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="taskId"></param>
    public SysTaskCommand(Comb taskId)
    {
        this.taskId = taskId;
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void Execute()
    {
        Task.Run(async () =>
        {
            // 注意：这里不能用using语句，原因是Task.Run不是异步调用，
            // 导致返回的Task被抛弃时，using语句会提前执行释放，导致仍在异步执行的方法失败
            IRunningContext rc = null;

            try
            {
                rc = Kernel.CreateRunningContext();
                await new SysTaskExecutor(rc).ExecuteAsync(rc, taskId, false);
            }
            catch (Exception ex)
            {
                // 记录日志
                Logger.Error($"执行任务{taskId}发生异常", ex);
                // 静默失败，不再继续抛出异常
            }
            finally
            {
                rc?.Dispose();
            }
        });
    }
}
