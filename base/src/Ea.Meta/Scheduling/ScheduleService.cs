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
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Ea.Concurrent;
using Ea.Meta;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IScheduleService))]
    sealed class ScheduleService : AbstractPrimaryMetaModelService, IScheduleService
    {
        private Dictionary<Comb, Schedule> scheduleDictionary;
        private Dictionary<Comb, List<Schedule>> moduleSchedulesMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Schedule Get(Comb id)
        {
            return scheduleDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Schedule group)
        {
            return scheduleDictionary.TryGetValue(id, out group);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<Schedule> Schedules
        {
            get { return scheduleDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return scheduleDictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public IList<Schedule> GetSchedulesByModule(IRunningContext runningContext, Comb moduleId)
        {
            List<Schedule> groups;
            if (GetModuleGroups(runningContext).TryGetValue(moduleId, out groups))
            {
                return groups.AsReadOnly();
            }
            return new List<Schedule>().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Dictionary<Comb, List<Schedule>> GetModuleGroups(IRunningContext runningContext)
        {
            return ConcurrentInitializer<Dictionary<Comb, List<Schedule>>>.EnsureInitialized( ref moduleSchedulesMap,
                                                                                                    delegate { return CreateModuleGroups(runningContext, Schedules); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            Kernel kernel = runningContext.Kernel;
            scheduleDictionary = new Dictionary<Comb, Schedule>();
            moduleSchedulesMap = new Dictionary<Comb, List<Schedule>>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, Schedule.META_ROOT, MetaSearchDepth.Children, true, false))
            {
                IPrimaryMetaModel model = metaItem.Deserialize<IPrimaryMetaModel>(kernel);
                if (model.XmlExceptions.Count > 0)
                {
                    Logger.Warn($"Primary meta model \"{model.MetaPath}\" xml error: {model.XmlExceptions[0].GetType()}.", model.XmlExceptions[0]);
                }

                Schedule schedule = (Schedule)model;
                runningContext.SetTemporary(model);
                scheduleDictionary.Add(schedule.Id, schedule);
                try
                {
                    model.Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        scheduleDictionary.Remove(schedule.Id);
                        result = null;
                        Logger.Error(schedule, ex);
                        continue;
                    }
                    throw;
                }

                List<Schedule> schedules;
                if (!moduleSchedulesMap.TryGetValue(schedule.Module.Id, out schedules))
                {
                    moduleSchedulesMap.Add(schedule.Module.Id, schedules = new List<Schedule>());
                }
                schedules.Add(schedule);
            }

            Comparison<Schedule> comparison = MetaModel.CreateDesigningDisplayNameComparer<Schedule>(runningContext);
            foreach(List<Schedule> schedules in moduleSchedulesMap.Values)
            {
                schedules.Sort(comparison);
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="schedules"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private static Dictionary<Comb, List<Schedule>> CreateModuleGroups(IRunningContext runningContext, IEnumerable<Schedule> schedules)
        {
            Dictionary<Comb, List<Schedule>>  moduleSchedules = new Dictionary<Comb, List<Schedule>>();
            foreach (Schedule schedule in schedules)
            {
                List<Schedule> list;
                if (!moduleSchedules.TryGetValue(schedule.Module.Id, out list))
                {
                    moduleSchedules.Add(schedule.Module.Id, list = new List<Schedule>());
                }
                list.Add(schedule);
            }
            Comparison<Schedule> comparison = MetaModel.CreateDesigningDisplayNameComparer<Schedule>(runningContext);
            foreach (List<Schedule> list in moduleSchedules.Values)
            {
                list.Sort(comparison);
            }
            return moduleSchedules;
        }
    }
}
