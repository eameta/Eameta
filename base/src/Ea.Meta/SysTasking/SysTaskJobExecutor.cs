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

using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Scheduling;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.SysTasking;

/// <summary>
/// 后台任务轮询
/// </summary>
[PollingJobDescription(Seconds = 10)]
[GuidAttribute("6424a103-256d-4c70-a4a2-fc49a1ee7383")] //03a124646d25704ca4a2fc49a1ee7383
sealed class SysTaskJobExecutor : IPollingJobExecutor
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task Execute()
    {
        SysTaskBentitySpec taskBentitySpec;
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            // 服务未启动（例如元数据设计态重启中）时跳过本轮
            IBentitySpecService bentitySpecService = runningContext.TryService<IBentitySpecService>();
            if (bentitySpecService == null || !bentitySpecService.TryGetValid<SysTaskBentitySpec>(out taskBentitySpec))
            {
                return;
            }
        }

        // 查询50个待完成任务
        const int MAX_COUNT = 50;
        // 当前时间
        DateTime now = DateTimeUtil.Now().ToUniversalTime();
        // 5分钟的执行阈值
        DateTime timeoutThreshold = now.AddMinutes(-SysTaskBentitySpec.TIMEOUT_THREAHOLD);

        SimpleTable tasks;
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"获取并锁定{MAX_COUNT}个任务"))
            {
                ICriteria criteria = trc.Actuator<IDao>()
                    .CreateCriteria(taskBentitySpec.EntityName)
                    .SetMaxResults(MAX_COUNT)
                    // 加更新锁 且 跳过已锁定记录
                    .SetLockOptions(new LockOptions(LockType.Update, LockConflictSolution.Skip))
                    // 限定为两类：新建、失败重试
                    .Add(VariableExpression.In(taskBentitySpec.StatusBfield.EntityFieldName, (int)SysTaskStatus.Created, (int)SysTaskStatus.Scheduled, (int)SysTaskStatus.FailedRetrying))
                    // 细化限制：新建 或 当前已到下次可执行时间
                    .Add(Expression.Or(
                        VariableExpression.Eq(taskBentitySpec.StatusBfield.EntityFieldName, (int)SysTaskStatus.Created),
                        VariableExpression.Le(taskBentitySpec.NextRunTimeBfield.EntityFieldName, now)
                        ))
                    // 锁定时间小于超时阈值（超时阈值=当前时间-阈值时长）
                    .Add(VariableExpression.Le(taskBentitySpec.LockTimeBfield.EntityFieldName, timeoutThreshold))
                    // 按下次可执行时间逆序
                    .AddOrder(Order.Asc(taskBentitySpec.NextRunTimeBfield.EntityField.ToExpression()));
                List<Comb> ids = criteria.ExecuteScalars<Comb>(taskBentitySpec.Bentity.Entity.IdField.ToExpression(), false);

                // 批量抢占
                if (ids.Count > 0)
                {
                    ICriteria updateCriteria = trc.Actuator<IDao>()
                        .CreateCriteria(taskBentitySpec.EntityName)
                        .AddSelect(ValueExpression.Create((int)SysTaskStatus.Processing))
                        .AddSelect(ValueExpression.Create(now))
                        .AddSelect(ValueExpression.Create(now))
                        .Add(VariableExpression.In(taskBentitySpec.Bentity.IdBfield.EntityFieldName, ids.ToArray()));

                    tasks = await trc.Actuator<IDao>()
                        .UpdateAsync(new string[]
                        {
                            taskBentitySpec.StatusBfield.EntityFieldName,
                            taskBentitySpec.LockTimeBfield.EntityFieldName,
                            taskBentitySpec.HeartbeatTimeBfield.EntityFieldName
                        },
                        updateCriteria,
                        new string[] { taskBentitySpec.Bentity.IdBfield.EntityFieldName }
                        );
                }
                else
                {
                    tasks = null;
                }

                trc.CommitTransaction();
            }
        }

        if (tasks == null)
        {
            return;
        }

        // 分别执行每一个后台任务
        foreach (SimpleTableRow row in tasks.Rows)
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext())
            {
                Comb taskId = row.Get<Comb>(tasks.Define.GetField(0).Name);
                Ea.Logging.LogContext.Current.UserKey = $"Job:{taskId}";
                SysTaskExecutor taskExecutor = new SysTaskExecutor(runningContext);
                try
                {
                    await taskExecutor.ExecuteAsync(runningContext, taskId, true);
                    WriteJobAudit(taskId, Ea.Logging.AuditResult.Success, null);
                }
                catch (Exception ex)
                {
                    WriteJobAudit(taskId, Ea.Logging.AuditResult.Failure, ex);
                    throw;
                }
            }
        }
    }

    /// <summary>
    /// 写系统任务执行审核日志
    /// </summary>
    /// <param name="taskId"></param>
    /// <param name="result"></param>
    /// <param name="error"></param>
    private static void WriteJobAudit(Comb taskId, Ea.Logging.AuditResult result, Exception error)
    {
        try
        {
            string detail = $"TaskId={taskId}" + (error == null ? String.Empty : $"; Error={error.Message}");
            Ea.Log.GetLogger(typeof(SysTaskJobExecutor)).Audit(Ea.Logging.AuditEntry.ForEvent(
                Ea.Logging.AuditCategory.Other, Ea.Logging.AuditAction.Other, result,
                Ea.Logging.AuditClient.Job, $"Job:{taskId}", 0, detail, "Job", taskId.ToString()));
        }
        catch
        {
            // 审核日志写入失败不影响任务执行
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Task OnEnd()
    {
        Principal.Clear();
        return Task.CompletedTask;
    }
}
