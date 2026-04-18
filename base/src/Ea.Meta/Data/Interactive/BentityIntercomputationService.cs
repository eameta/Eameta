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
using Ea.Data.Interactive;
using Ea.Meta;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityIntercomputationService), typeof(IBentityService))]
    sealed class BentityIntercomputationService : AbstractPrimaryMetaModelService, IBentityIntercomputationService
    {
        private Dictionary<Comb, AbstractBentityIntercomputation> idDictionary;
        private Dictionary<string, IList<AbstractBentityIntercomputation>> entityDictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public T Get<T>(Comb id) where T : AbstractBentityIntercomputation
        {
            return (T)idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="bentityIntercomputation"></param>
        /// <returns></returns>
        public bool TryGet<T>(Comb id, out T bentityIntercomputation) where T : AbstractBentityIntercomputation
        {
            if (idDictionary.TryGetValue(id, out AbstractBentityIntercomputation bi))
            {
                bentityIntercomputation = (T)bi;
                return true;
            }

            bentityIntercomputation = default;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<AbstractBentityIntercomputation> Intercomputations
        {
            get { return idDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="intercomputations"></param>
        /// <returns></returns>
        public bool TryGetAll(string entityName, out IList<AbstractBentityIntercomputation> intercomputations)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return entityDictionary.TryGetValue(entityName, out intercomputations);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idDictionary.Values;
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
            idDictionary = new Dictionary<Comb, AbstractBentityIntercomputation>();
            entityDictionary = new Dictionary<string, IList<AbstractBentityIntercomputation>>();

            Dictionary<string, List<AbstractBentityIntercomputation>> entityList = new Dictionary<string, List<AbstractBentityIntercomputation>>();
            foreach (AbstractBentityIntercomputation intercomputation in MetaUtil.GetAllEvery<AbstractBentityIntercomputation>(runningContext, AbstractBentityIntercomputation.META_PATH, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)intercomputation).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(intercomputation, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                idDictionary.Add(intercomputation.Id, intercomputation);
                List<AbstractBentityIntercomputation> list;
                if (!entityList.TryGetValue(intercomputation.EntityName, out list))
                {
                    entityList.Add(intercomputation.EntityName, list = new List<AbstractBentityIntercomputation>());
                }
                list.Add(intercomputation);
            }

            foreach(KeyValuePair<string, List<AbstractBentityIntercomputation>> pair in entityList)
            {
                entityDictionary.Add(pair.Key, pair.Value.AsReadOnly());
            }

            return result;
        }
    }
}
