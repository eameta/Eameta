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

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Ea.Diagnostics;
using Quartz;
using Quartz.Impl.Matchers;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SchedulerInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();

            IScheduler scheduler = ((SchedulerService)runningContext.Service<ISchedulerService>()).GetScheduler();

            builder.AppendLine("------------ Summary --------------")
               .AppendLine(scheduler.GetMetaData().GetAwaiter().GetResult().GetSummary())
               .AppendLine("-------------------------------");

            builder.AppendLine(string.Format("TriggerListeners {0}", scheduler.ListenerManager.GetTriggerListeners().Count));
            foreach (ITriggerListener triggerListener in scheduler.ListenerManager.GetTriggerListeners())
            {
                builder.AppendLine(triggerListener.Name);
            }

            builder.AppendLine(string.Format("JobListeners {0}", scheduler.ListenerManager.GetJobListeners().Count));
            foreach (IJobListener jobListener in scheduler.ListenerManager.GetJobListeners())
            {
                builder.AppendLine(jobListener.Name);
            }

            IReadOnlyCollection<string> cns;
            if ((cns = scheduler.GetCalendarNames().GetAwaiter().GetResult()) != null)
            {
                builder.AppendFormat("CalendarNames = {0}", cns.Count).AppendLine().Append("   ");
                AddStrings(builder, cns);
                builder.AppendLine();
            }

            // Currently Executing Jobs
            IReadOnlyCollection<IJobExecutionContext> jobs = scheduler.GetCurrentlyExecutingJobs().GetAwaiter().GetResult();
            builder.AppendLine().AppendFormat("Currently Executing Jobs = {0}", jobs.Count).AppendLine();
            foreach (IJobExecutionContext job in jobs)
            {
                builder.Append("   ")
                   .AppendFormat("Key = {0}", job.JobDetail.Key)
                   .AppendFormat(", FireTimeUtc = {0}", job.FireTimeUtc)
                   .AppendFormat(", NextFireTimeUtc = {0}", job.NextFireTimeUtc)
                   .AppendLine();
            }

            // Job Groups
            IReadOnlyCollection<string> jgns = scheduler.GetJobGroupNames().GetAwaiter().GetResult();
            builder.AppendLine().AppendFormat("Job Groups = {0}", jgns.Count).AppendLine();
            foreach (string groupName in jgns)
            {
                IReadOnlyCollection<JobKey> jks = scheduler.GetJobKeys(Quartz.Impl.Matchers.GroupMatcher<JobKey>.GroupEquals(groupName)).GetAwaiter().GetResult();
                builder.AppendFormat("   Job Group = {0}, Jobs = {1}", groupName, jks.Count).AppendLine();
                foreach (JobKey jobKey in jks)
                {
                    IJobDetail job = scheduler.GetJobDetail(jobKey).GetAwaiter().GetResult();

                    builder.AppendFormat("      Job = {0}", jobKey.Name)
                       .AppendFormat(", Stateful = {0}", job.ConcurrentExecutionDisallowed)
                       .AppendLine();
                }
            }

            // Job Triggers
            foreach (string triggerGroupName in scheduler.GetTriggerGroupNames().GetAwaiter().GetResult())
            {
                builder.AppendLine().AppendFormat("Trigger Group = {0}", triggerGroupName).AppendLine();
                foreach (TriggerKey triggerKey in scheduler.GetTriggerKeys(GroupMatcher<TriggerKey>.GroupContains(triggerGroupName)).GetAwaiter().GetResult())
                {
                    builder.AppendFormat("      Trigger = {0}", triggerKey.Name);
                    ITrigger trigger = scheduler.GetTrigger(triggerKey).GetAwaiter().GetResult();
                    builder.AppendFormat("(Job {0})", trigger.JobKey);
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="strings"></param>
        private static void AddStrings(StringBuilder builder, IReadOnlyCollection<string> strings)
        {
            bool first = true;
            foreach (string _string in strings)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(", ");
                }
                builder.Append(_string);
            }
        }
    }
}
