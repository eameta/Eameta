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
    /// 调度任务触发
    /// </summary>
    public abstract class ScheduleTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetBrief(IRunningContext runningContext)
        {
            return GetBriefImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract string GetBriefImpl(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        /// <param name="jobDetail"></param>
        /// <param name="scheduleTime"></param>
        /// <returns></returns>
        internal TriggerBuilder CreateBuilder(IRunningContext runningContext, IScheduler scheduler, IJobDetail jobDetail, ScheduleTime scheduleTime)
        {
            TriggerBuilder triggerBuilder = TriggerBuilder.Create();
            triggerBuilder.WithIdentity(scheduleTime.Id.ToString(), nameof(UsualJobGroup.Schedule)).ForJob(jobDetail);
            ProcessBuilder(runningContext, scheduler, jobDetail, scheduleTime, triggerBuilder);
            return triggerBuilder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        /// <param name="jobDetail"></param>
        /// <param name="scheduleTime"></param>
        /// <param name="triggerBuilder"></param>
        protected abstract void ProcessBuilder(IRunningContext runningContext, IScheduler scheduler, IJobDetail jobDetail, ScheduleTime scheduleTime, TriggerBuilder triggerBuilder);
    }
}
