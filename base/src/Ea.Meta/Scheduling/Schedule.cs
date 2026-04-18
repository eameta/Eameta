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

using Ea.Acting;
using Ea.Expressive;
using Ea.Xml;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Scheduling
{
    /// <summary>
    /// 调度任务
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b3956d03-1561-474f-8a6c-c6ada1d39d05")] //036d95b361154f478a6cc6ada1d39d05
    public sealed class Schedule : PrimaryMetaModelWithDisplayNameCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_ROOT = "Schedule";

        private Module module;
        ScheduleTimes times;
        private ActionSet actionSet;

        /// <summary>
        /// 
        /// </summary>
        public Comb ModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Module Module
        {
            get { return module; }
        }

        /// <summary>
        /// 时间表
        /// </summary>
        public ScheduleTimes Times
        {
            get { return times ??= new ScheduleTimes(this); }
        }

        /// <summary>
        /// 动作集
        /// </summary>
        public ActionSet ActionSet
        {
            get => actionSet ?? SetActionSet(new ActionSet());
            set => SetActionSet(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActionSet);
            }
            actionSet = value;
            return actionSet;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_ROOT, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!runningContext.Service<IModuleService>().TryGet(ModuleId, out module))
            {
                module = Module.Unknow;
            }

            ActionSet.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="context"></param>
        internal void Execute(IRunningContext runningContext, IJobExecutionContext context)
        {
            ActionSet.Execute(runningContext, ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        internal void AddSchedule(IRunningContext runningContext, IScheduler scheduler)
        {
            string group = nameof(UsualJobGroup.Schedule);
            string jobName = Id.ToString();
            JobDataMap jobDataMap = new JobDataMap();
            jobDataMap.Add(nameof(Id), Id.ToString());

            IJobDetail jobDetail = JobBuilder.Create<ScheduleJob>()
                .WithIdentity(jobName, group)
                .SetJobData(jobDataMap)
                .WithDescription(DisplayName.Get(runningContext))
                .Build();

            bool first = true;
            foreach(ScheduleTime time in Times)
            {
                ITrigger trigger = time.Create(runningContext, scheduler, jobDetail);
                if (first)
                {
                    scheduler.ScheduleJob(jobDetail, trigger);
                    first = false;
                }
                else
                {
                    scheduler.ScheduleJob(trigger);
                }
            }
        }
    }
}
