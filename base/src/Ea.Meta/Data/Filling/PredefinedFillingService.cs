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

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IPredefinedFillingService), typeof(IBentityService))]
    internal sealed class PredefinedFillingService : AbstractPrimaryMetaModelService, IPredefinedFillingService
    {
        private readonly ICollection<PredefinedFilling> emptyFillings = new List<PredefinedFilling>().AsReadOnly();

        private Dictionary<Comb, PredefinedFilling> idDictionary;
        private Dictionary<string, List<PredefinedFilling>> entityFillings;

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<PredefinedFilling> Fillings
        {
            get { return idDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<PredefinedFilling> GetFillingsByEntity(string entityName)
        {
            List<PredefinedFilling> fillings;
            if (entityFillings.TryGetValue(entityName, out fillings))
            {
                return fillings.AsReadOnly();
            }
            return emptyFillings;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="filling"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out PredefinedFilling filling)
        {
            return idDictionary.TryGetValue(id, out filling);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PredefinedFilling Get(Comb id)
        {
            return idDictionary[id];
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

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;

            Kernel kernel = runningContext.Kernel;
            idDictionary = new Dictionary<Comb, PredefinedFilling>();
            entityFillings = new Dictionary<string, List<PredefinedFilling>>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, PredefinedFilling.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                PredefinedFilling filling = metaItem.Deserialize<PredefinedFilling>(kernel);
                try
                {
                    ((IPrimaryMetaModel)filling).Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(filling, "Fail to initialize PredefinedFilling.", ex);
                        continue;
                    }
                    throw;
                }

                idDictionary.Add(filling.Id, filling);

                List<PredefinedFilling> fillings;
                if (!entityFillings.TryGetValue(filling.TargetEntityName, out fillings))
                {
                    entityFillings.Add(filling.TargetEntityName, fillings = new List<PredefinedFilling>());
                }
                fillings.Add(filling);
            }

            IComparer<PredefinedFilling> comparer = PredefinedFilling.CreateComparer(runningContext);
            foreach(List<PredefinedFilling> list in entityFillings.Values)
            {
                list.Sort(comparer);
            }

            return result;
        }

        #endregion
    }
}