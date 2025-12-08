using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 任务现状
    /// </summary>
    public class JobSituation
    {
        readonly IJobDetail jobDetail;
        readonly IReadOnlyCollection<ITrigger> triggers;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        /// <param name="jobDetail"></param>
        /// <param name="triggers"></param>
        internal JobSituation(ISchedulerService service, IJobDetail jobDetail, IReadOnlyCollection<ITrigger> triggers)
        {
            Name = jobDetail.Key.Name;
            Group = jobDetail.Key.Group;
            Description = jobDetail.Description;

            IScheduler scheduler = ((SchedulerService)service).GetScheduler();

            this.jobDetail = jobDetail;
            this.triggers = triggers;
            DateTimeOffset previous = DateTimeOffset.MinValue;
            DateTimeOffset next = DateTimeOffset.MaxValue;
            if (triggers.Count > 0)
            {
                foreach (ITrigger trigger in triggers)
                {
                    DateTimeOffset? _previous = trigger.GetPreviousFireTimeUtc()?.ToLocalTime();
                    if (_previous != null)
                    {
                        previous = DateTimeUtil.Max(previous, _previous.Value);
                    }

                    DateTimeOffset? _next = trigger.GetNextFireTimeUtc()?.ToLocalTime();
                    if (_next != null)
                    {
                        next = DateTimeUtil.Min(next, _next.Value);
                    }

                    TriggerState triggerState = scheduler.GetTriggerState(trigger.Key).Result;
                    if (triggerState == TriggerState.Paused)
                    {
                        IsPaused = true;
                    }
                }
            }

            PreviousFireTime = previous;
            NextFireTime = next;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Group
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsPaused
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Description
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? PreviousFireTime
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset? NextFireTime
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        public async void Pause(ISchedulerService service)
        {
            IScheduler scheduler = ((SchedulerService)service).GetScheduler();
            await scheduler.PauseJob(jobDetail.Key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        public async void Resume(ISchedulerService service)
        {
            IScheduler scheduler = ((SchedulerService)service).GetScheduler();
            await scheduler.ResumeJob(jobDetail.Key);
        }
    }
}
