using System;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    public interface IScheduleService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Schedule Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="schedule"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out Schedule schedule);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        IList<Schedule> GetSchedulesByModule(IRunningContext runningContext, Comb moduleId);


        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<Schedule> Schedules { get; }
    }
}
