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
using Ea.Data;
using Ea.Data.Computing;
using Ea.Data.Inner;
using Ea.Data.Listening;
using Ea.Data.Primitive;
using Ea.Data.Redundant;
using Ea.Meta;
using Ea.Properties;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IDataTriggerService), 
        typeof(IBentityService), typeof(IBentitySpecService), typeof(IDataListeningService),
        typeof(IBentityComputingService), typeof(IBentityScalarService), typeof(RedundantService))]
    internal sealed class DataTriggerService : AbstractService, IDataTriggerService
    {
        private readonly IList<IDataTrigger> emptyTriggers = new List<IDataTrigger>().AsReadOnly();

        private Dictionary<Comb, IDataTrigger> idDictionary;
        private Dictionary<string, List<IDataTrigger>> entityTriggerLists;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="trigger"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out IDataTrigger trigger)
        {
            return idDictionary.TryGetValue(id, out trigger);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<IDataTrigger> GetTriggersByEntity(string entityName)
        {
            List<IDataTrigger> triggers;
            return entityTriggerLists.TryGetValue(entityName, out triggers) ? triggers.AsReadOnly() : emptyTriggers;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            idDictionary = new Dictionary<Comb, IDataTrigger>();
            entityTriggerLists = new Dictionary<string, List<IDataTrigger>>();

            foreach(IDataTriggerProvider provider in runningContext.Kernel.Extension.CreateInstances<IDataTriggerProvider>())
            {
                foreach(IDataTrigger trigger in provider.GetAll(runningContext))
                {
                    if (String.IsNullOrEmpty(trigger.EntityName))
                    {
                        throw new EaException(String.Format("Trigger's EntityName is null or empty (Provider = {0}).", provider.GetType()));
                    }

                    try
                    {
                        idDictionary.Add(trigger.Id, trigger);
                    }
                    catch(ArgumentException ex)
                    {
                        IDataTrigger existed = idDictionary[trigger.Id];
                        throw new EaException($"Trigger's id is duplicated (EntityName = {trigger.EntityName}, Type = {trigger.GetType()}, Provider = {provider.GetType()}) with (EntityName = {existed.EntityName}, Type = {existed.GetType()}).", ex);
                    }

                    List<IDataTrigger> triggerList;
                    if (!entityTriggerLists.TryGetValue(trigger.EntityName, out triggerList))
                    {
                        triggerList = new List<IDataTrigger>();
                        entityTriggerLists.Add(trigger.EntityName, triggerList);
                    }
                    triggerList.Add(trigger);
                }
            }

            foreach(List<IDataTrigger> triggers in entityTriggerLists.Values)
            {
                triggers.Sort(delegate(IDataTrigger trigger1, IDataTrigger trigger2)
                {
                    return trigger1.Id.CompareTo(trigger2.Id);
                });
            }
        }

        #endregion
    }
}