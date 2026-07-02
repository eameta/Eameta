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

namespace Ea.Tasking;

/// <summary>
/// 任务轮询
/// </summary>
[PollingJobDescription(Seconds = 1)]
[GuidAttribute("6424a103-256d-4c70-a4a2-fc49a1ee7383")] //03a124646d25704ca4a2fc49a1ee7383
sealed class TaskJobExecutor : IPollingJobExecutor
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task Execute()
    {
        TaskBentitySpec taskBentitySpec;
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            if (!BentitySpec.TryGetValid<TaskBentitySpec>(runningContext, out taskBentitySpec))
            {
                return;
            }

            // 查询50个待完成任务
            const int MAX_COUNT = 50;

            DateTime now = DateTimeUtil.Now().ToUniversalTime();
            // 5分钟的执行阈值
            DateTime timeoutThreshold = now.AddMinutes(-TaskBentitySpec.TIMEOUT_THREAHOLD);
            SimpleTable tasks;

            using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"获取并锁定{MAX_COUNT}个任务"))
            {
                ICriteria criteria = trc.Actuator<IDao>()
                    .CreateCriteria(taskBentitySpec.EntityName)
                    .SetMaxResults(MAX_COUNT)
                    // 加更新锁 且 跳过已锁定记录
                    .SetLockOptions(new LockOptions(LockType.Update, LockConflictSolution.Skip))
                    // 限定为两类：新建、失败重试
                    .Add(VariableExpression.In(taskBentitySpec.StatusBfield.EntityFieldName, (int)TaskStatus.Created, (int)TaskStatus.FailedRetrying))
                    // 细化限制：新建 或 当前已到下次可执行时间
                    .Add(Expression.Or(
                        VariableExpression.Eq(taskBentitySpec.StatusBfield.EntityFieldName, (int)TaskStatus.Created),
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
                        .AddSelect(ValueExpression.Create((int)TaskStatus.Processing))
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

            if (tasks == null)
            {
                return;
            }

            TaskExecutor taskExecutor = new TaskExecutor(runningContext);
            foreach (SimpleTableRow row in tasks.Rows)
            {
                Comb taskId = row.Get<Comb>(tasks.Define.GetField(0).Name);
                await taskExecutor.ExecuteAsync(runningContext, taskId, true);
            }
        }
    }
}
