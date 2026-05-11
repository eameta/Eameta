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
using Quartz.Impl;
using Quartz.Impl.Matchers;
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
    [Service(typeof(ISchedulerService))]
    sealed class SchedulerService: AbstractService, ISchedulerService
    {
        private IScheduler scheduler;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal IScheduler GetScheduler()
        {
            return scheduler;
        }

        /// <summary>
        /// 暂停
        /// </summary>
        public async Task PauseAll()
        {
            await scheduler.PauseAll();
        }

        /// <summary>
        /// 恢复运行
        /// </summary>
        public async Task ResumeAll()
        {
            await scheduler.ResumeAll();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        public List<JobSituation> GetJobs(string groupName)
        {
            GroupMatcher<JobKey> groupMatcher = groupName == null ? GroupMatcher<JobKey>.AnyGroup() : GroupMatcher<JobKey>.GroupEquals(groupName);
            List<JobSituation> jobStatuations = new List<JobSituation>();
            foreach(JobKey jobKey in scheduler.GetJobKeys(groupMatcher).GetAwaiter().GetResult())
            {
                IJobDetail jobDetail = scheduler.GetJobDetail(jobKey).GetAwaiter().GetResult();
                IReadOnlyCollection<ITrigger> triggers = scheduler.GetTriggersOfJob(jobKey).GetAwaiter().GetResult();
                jobStatuations.Add(new JobSituation(this, jobDetail, triggers));
            }
            jobStatuations.Sort((js1, js2) => string.Compare(js1.Description, js2.Description));
            return jobStatuations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);

            StdSchedulerFactory factory = new StdSchedulerFactory();
            scheduler = factory.GetScheduler().GetAwaiter().GetResult();

            AddPollingJobs(runningContext, scheduler);

            foreach(IJobImporter jobImporter in runningContext.Kernel.Extension.CreateInstances<IJobImporter>())
            {
                jobImporter.Process(runningContext, scheduler);
            }

            scheduler.Start();
        }

        #region 系统轮询任务

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        private void AddPollingJobs(IRunningContext runningContext, IScheduler scheduler)
        {
            foreach(Type executorType in runningContext.Kernel.Extension.SimpleClass(typeof(IPollingJobExecutor)).Types)
            {
                Type jobType = typeof(PollingJob<>).MakeGenericType(executorType);
                AddPollingJob(runningContext, scheduler, jobType, executorType);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        /// <param name="jobType"></param>
        /// <param name="executorType"></param>
        private void AddPollingJob(IRunningContext runningContext, IScheduler scheduler, Type jobType, Type executorType)
        {
            string group = nameof(UsualJobGroup.Polling);
            string jobName = Util.GetTypeFixedId(executorType).ToString();

            IJobDetail job = JobBuilder.Create(jobType)
                .WithIdentity(jobName, group)
                .WithDescription(runningContext.Kernel.Resource.GetString(executorType) ?? executorType.Name)
                .Build();

            // 获取时间间隔
            TimeSpan interval = GetPollingJobInterval(runningContext, executorType);

            ITrigger trigger = TriggerBuilder.Create()
                .WithIdentity(jobName, group)
                .StartNow()
                .WithSimpleSchedule(x => x
                    .WithInterval(interval)
                    .RepeatForever())
                .Build();

            scheduler.ScheduleJob(job, trigger);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="executorType"></param>
        /// <returns></returns>
        private TimeSpan GetPollingJobInterval(IRunningContext runningContext, Type executorType)
        {
            PollingJobDescriptionAttribute attr = Util.GetSingleAttribute<PollingJobDescriptionAttribute>(executorType, false);
            return new TimeSpan(attr.Hours, attr.Minutes, attr.Seconds);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStop(IRunningContext runningContext)
        {
            base.OnStop(runningContext);
            scheduler.Clear();
        }
    }
}
