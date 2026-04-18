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

using Ea.Meta;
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
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d3297c03-e781-4d91-b151-5eefe6784611")] //037c29d381e7914db1515eefe6784611
    public sealed class ScheduleTime: SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 日历
        /// </summary>
        public ScheduleCalendar Calendar
        {
            get;
            set;
        }

        /// <summary>
        /// 触发
        /// </summary>
        public ScheduleTrigger Trigger
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Schedule;

        /// <summary>
        /// 
        /// </summary>
        internal Schedule Schedule
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Schedule.Times), Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{Trigger?.GetBrief(runningContext)}/{Calendar?.GetBrief(runningContext)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="scheduler"></param>
        /// <param name="jobDetail"></param>
        /// <returns></returns>
        internal ITrigger Create(IRunningContext runningContext, IScheduler scheduler, IJobDetail jobDetail)
        {
            TriggerBuilder triggerBuilder = Trigger.CreateBuilder(runningContext, scheduler, jobDetail, this);

            if (Calendar != null)
            {
                // 暂不实现
            }

            return triggerBuilder.Build();
        }
    }
}
