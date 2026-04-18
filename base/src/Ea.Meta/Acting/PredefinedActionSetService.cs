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
using Ea.Meta;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IPredefinedActionSetService), typeof(IModuleService))]
    sealed class PredefinedActionSetService : AbstractPrimaryMetaModelService, IPredefinedActionSetService
    {
        private Dictionary<Comb, PredefinedActionSet> dictionary;
        private Dictionary<string, IPrimaryMetaModel> primaryModels;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PredefinedActionSet Get(Comb id)
        {
            try
            {
                return dictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new KeyNotFoundException($"Not found PredefinedActionSet by id \"{id}\".", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="predefinedActionSet"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out PredefinedActionSet predefinedActionSet)
        {
            return dictionary.TryGetValue(id, out predefinedActionSet);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public List<PredefinedActionSet> GetAll(Comb moduleId)
        {
            return CUtil.Filter(dictionary.Values, delegate(PredefinedActionSet predefinedActionSet) { return predefinedActionSet.Module.Id == moduleId; });
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<PredefinedActionSet> ActionSets
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return primaryModels.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override bool TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            return primaryModels.TryGetValue(path, out model);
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
            dictionary = new Dictionary<Comb, PredefinedActionSet>();
            primaryModels = new Dictionary<string, IPrimaryMetaModel>();
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, PredefinedActionSet.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                PredefinedActionSet predefinedActionSet = metaItem.Deserialize<PredefinedActionSet>(kernel);
                dictionary.Add(predefinedActionSet.Id, predefinedActionSet);
                primaryModels.Add(predefinedActionSet.MetaPath, predefinedActionSet);
                try
                {
                    ((IPrimaryMetaModel)predefinedActionSet).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        dictionary.Remove(predefinedActionSet.Id);
                        primaryModels.Remove(predefinedActionSet.MetaPath);
                        result = ex.Message;
                        Logger.Error(predefinedActionSet, $"Fail to initialize {nameof(PredefinedActionSet)}.", ex);
                        continue;
                    }
                    throw;
                }
            }
            return result;
        }
    }
}
