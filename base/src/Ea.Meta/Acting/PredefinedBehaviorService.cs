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
    [Service(typeof(IPredefinedBehaviorService), typeof(IModuleService))]
    sealed class PredefinedBehaviorService : AbstractPrimaryMetaModelService, IPredefinedBehaviorService
    {
        private Dictionary<Comb, PredefinedBehavior> dictionary;
        private Dictionary<string, IPrimaryMetaModel> primaryModels;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PredefinedBehavior Get(Comb id)
        {
            try
            {
                return dictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new KeyNotFoundException($"Not found PredefinedBehavior by id \"{id}\".", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="predefinedBehavior"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out PredefinedBehavior predefinedBehavior)
        {
            return dictionary.TryGetValue(id, out predefinedBehavior);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public List<PredefinedBehavior> GetAll(Comb moduleId)
        {
            return CUtil.Filter(dictionary.Values, predefinedBehavior => { return predefinedBehavior.Module.Id == moduleId; });
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<PredefinedBehavior> Behaviors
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
            dictionary = new Dictionary<Comb, PredefinedBehavior>();
            primaryModels = new Dictionary<string, IPrimaryMetaModel>();

            // 先将模型加入，因为初始化过程中可能用到别的模型
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, PredefinedBehavior.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                PredefinedBehavior predefinedBehavior = metaItem.Deserialize<PredefinedBehavior>(kernel);
                dictionary.Add(predefinedBehavior.Id, predefinedBehavior);
                primaryModels.Add(predefinedBehavior.MetaPath, predefinedBehavior);
            }

            // 初始化
            foreach (PredefinedBehavior predefinedBehavior in dictionary.Values)
            {
                try
                {
                    ((IPrimaryMetaModel)predefinedBehavior).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        dictionary.Remove(predefinedBehavior.Id);
                        primaryModels.Remove(predefinedBehavior.MetaPath);
                        result = ex.Message;
                        Logger.Error(predefinedBehavior, $"Fail to initialize {nameof(PredefinedBehavior)}.", ex);
                        continue;
                    }
                    throw;
                }
            }
            return result;
        }
    }
}
