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

using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    [DisallowConcurrentExecution]
    sealed class ScheduleJob : AbstractJob
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        protected override async Task Execute(IJobExecutionContext context)
        {
            Comb scheduleId = Plain.DeserializeComb((string)context.MergedJobDataMap[nameof(Schedule.Id)]);

            Schedule schedule;
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(ScheduleJob)))
            {
                schedule = runningContext.Service<IScheduleService>().Get(scheduleId);

                using(ITransactionalRunningContext trc = runningContext.BeginTransaction($"执行{runningContext.GetString(typeof(Schedule))}：{schedule.GetDesigningDisplayName(runningContext)}。"))
                {
                    schedule.Execute(trc, context);
                }
            }
        }
    }
}
