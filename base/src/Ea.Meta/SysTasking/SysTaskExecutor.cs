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

using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.SysTasking;

/// <summary>
/// 任务执行器
/// </summary>
public sealed class SysTaskExecutor
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private readonly SysTaskBentitySpec bentitySpec;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    public SysTaskExecutor(IRunningContext runningContext)
    {
        bentitySpec = BentitySpec.Get<SysTaskBentitySpec>(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskId"></param>
    /// <param name="skipAcquiring">是否跳过任务抢占</param>
    /// <returns></returns>
    public async Task ExecuteAsync(IRunningContext runningContext, Comb taskId, bool skipAcquiring)
    {
        // ========== 阶段一：抢占任务（短事务）==========
        if (!skipAcquiring)
        {
            var acquired = await TryAcquireTaskAsync(runningContext, taskId);
            if (!acquired)
            {
                // 未抢占成功，说明已被其他节点处理
                Logger.Info($"任务抢占失败{taskId}");
                return;
            }
            // 任务抢占成功
            Logger.Info($"任务抢占成功{taskId}");
        }

        // ========== 阶段二：执行业务逻辑（无锁）==========
        var heartbeatCts = new CancellationTokenSource();
        var heartbeatTask = StartHeartbeatAsync(runningContext, taskId, heartbeatCts.Token);

        try
        {
            var task = await runningContext.Service<ISysTaskService>().GetAsync(runningContext, taskId);

            if (!task.UserKey.IsEmpty)
            {
                IClient client = ClientManager.GetInstance(runningContext.Kernel).Get<SysTaskClient>();
                Identity identity = runningContext.Service<IIdentityService>().LoginByUser(runningContext, task.UserKey, client, string.Empty);
                Principal principal = PrincipalUtil.Create(runningContext, identity);
                Principal.SetCurrent(principal);
            }

            // 执行真正的业务逻辑（可能耗时，无数据库事务包裹）
            await DoRealWorkAsync(runningContext, task);

            // ========== 阶段三：更新结果（短事务）==========
            await UpdateSysTaskStatusAsync(runningContext, taskId, SysTaskStatus.Success, null);
        }
        catch (Exception ex)
        {
            Logger.Error($"任务执行发生异常{taskId}", ex);
            // 执行失败，根据重试次数决定状态
            var task = await runningContext.Service<ISysTaskService>().GetAsync(runningContext, taskId);
            if (task.RetryCount >= task.MaxRetryCount)
            {
                await UpdateSysTaskStatusAsync(runningContext, taskId, SysTaskStatus.Dead, ex);
            }
            else
            {
                await RetryNextAsync(runningContext, task, ex);
            }
        }
        finally
        {
            // 停止心跳
            heartbeatCts.Cancel();
            try
            {
                await heartbeatTask;
            }
            catch
            {
            }
            Principal.Clear();
        }
    }

    #region 抢占任务（原子操作，短事务）

    /// <summary>
    /// 抢占任务（原子操作，短事务）
    /// </summary>
    private async Task<bool> TryAcquireTaskAsync(IRunningContext runningContext, Comb taskId)
    {
        var now = DateTimeOffset.UtcNow;
        var timeoutThreshold = now.AddMinutes(-5); // 5 分钟超时阈值

        // 使用原始 SQL 确保原子性和锁控制
        // 关键：WHERE 条件确保只有 Created 或 FailedRetrying 且超时的任务可被抢占
        /*
            UPDATE Tasks 
            SET Status = 'Processing',
                LockTime = {now},
                HeartbeatTime = {now}
            WHERE Id = {taskId}
              AND Status IN ('Created', 'Failed_Retrying')
              AND (Status = 'Created' OR NextRunTime <= {now})
              AND LockTime < {timeoutThreshold}
        */

        DataKey dataKey = new DataKey(bentitySpec.Bentity.Entity.Sn, taskId);

        NameObjectCollection fieldNameValues = new();
        fieldNameValues[bentitySpec.StatusBfield.EntityFieldName] = (int)SysTaskStatus.Processing;
        fieldNameValues[bentitySpec.LockTimeBfield.EntityFieldName] = now;
        fieldNameValues[bentitySpec.HeartbeatTimeBfield.EntityFieldName] = now;

        Expression condition = Expression.And(
            VariableExpression.In(bentitySpec.StatusBfield.EntityFieldName, (int)SysTaskStatus.Created, (int)SysTaskStatus.Scheduled, (int)SysTaskStatus.FailedRetrying),
            Expression.Or(
                VariableExpression.Eq(bentitySpec.StatusBfield.EntityFieldName, (int)SysTaskStatus.Created),
                VariableExpression.Le(bentitySpec.NextRunTimeBfield.EntityFieldName, now)
                ),
            VariableExpression.Lt(bentitySpec.LockTimeBfield.EntityFieldName, timeoutThreshold)
            );

        IDao dao = runningContext.Actuator<IDao>();
        int rowsAffected = await dao.UpdateAsync(dataKey, fieldNameValues, condition);
        return rowsAffected > 0;
    }

    #endregion

    #region 更新任务状态（短事务）

    /// <summary>
    /// 更新任务状态（短事务）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskId"></param>
    /// <param name="status"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    private async Task UpdateSysTaskStatusAsync(IRunningContext runningContext, Comb taskId, SysTaskStatus status, Exception error)
    {
        DataKey dataKey = new DataKey(bentitySpec.Bentity.Entity.Sn, taskId);

        NameObjectCollection fieldNameValues = new();
        fieldNameValues[bentitySpec.StatusBfield.EntityFieldName] = (int)status;

        if (status == SysTaskStatus.Success)
        {
            fieldNameValues[bentitySpec.FinishTimeBfield.EntityFieldName] = DateTimeOffset.UtcNow;
            fieldNameValues[bentitySpec.LockTimeBfield.EntityFieldName] = DateTimeOffset.MinValue;
        }
        else
        {
            fieldNameValues[bentitySpec.ErrorMsgBfield.EntityFieldName] = error != null ? EaException.MessageAndStack(error) : null;
            fieldNameValues[bentitySpec.LockTimeBfield.EntityFieldName] = DateTimeOffset.MinValue;
        }

        await runningContext.Actuator<IDao>().UpdateAsync(dataKey, fieldNameValues, null);
    }

    #endregion

    #region 心跳续约（防止长任务被超时回收误杀）

    /// <summary>
    /// 心跳续约（防止长任务被超时回收误杀）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskId"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    private async Task StartHeartbeatAsync(IRunningContext runningContext, Comb taskId, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(30000, token); // 每 30 秒心跳一次

                DataKey dataKey = new DataKey(bentitySpec.Bentity.Entity.Sn, taskId);

                NameObjectCollection fieldNameValues = new();
                fieldNameValues[bentitySpec.HeartbeatTimeBfield.EntityFieldName] = DateTimeOffset.UtcNow;

                await runningContext.Actuator<IDao>().UpdateAsync(dataKey, fieldNameValues, null);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                Logger.Warn($"Heartbeat failed: {ex.Message}");
            }
        }
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskInstance"></param>
    /// <param name="ex"></param>
    /// <returns></returns>
    private static async Task RetryNextAsync(IRunningContext runningContext, SysTaskInstance taskInstance, Exception ex)
    {
        // 指数退避：1, 2, 4, 8, 16 分钟
        var delayMinutes = (int)Math.Pow(2, taskInstance.RetryCount);
        var nextRunTime = DateTimeOffset.UtcNow.AddMinutes(delayMinutes);

        SysTaskBentitySpec bentitySpec = BentitySpec.Get<SysTaskBentitySpec>(runningContext);
        DataKey dataKey = new DataKey(bentitySpec.Bentity.Entity.Sn, taskInstance.Id);

        NameObjectCollection fieldNameValues = new();
        fieldNameValues[bentitySpec.StatusBfield.EntityFieldName] = (int)SysTaskStatus.FailedRetrying;
        fieldNameValues[bentitySpec.RetryCountBfield.EntityFieldName] = taskInstance.RetryCount + 1;
        fieldNameValues[bentitySpec.NextRunTimeBfield.EntityFieldName] = nextRunTime;
        fieldNameValues[bentitySpec.LockTimeBfield.EntityFieldName] = DateTimeOffset.MinValue;
        fieldNameValues[bentitySpec.ErrorMsgBfield.EntityFieldName] = EaException.MessageAndStack(ex);

        await runningContext.Actuator<IDao>().UpdateAsync(dataKey, fieldNameValues, null);
    }

    /// <summary>
    /// 真正的业务逻辑（根据 TaskType 分发）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskInstance"></param>
    private async Task DoRealWorkAsync(IRunningContext runningContext, SysTaskInstance taskInstance)
    {
        await taskInstance.ExecuteAsync(runningContext);
    }
}
