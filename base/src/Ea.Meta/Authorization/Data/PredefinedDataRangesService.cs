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
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Meta;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ServiceAttribute(typeof(IPredefinedDataRangesService), typeof(IBentityService), typeof(IDataRangeService))]
    sealed class PredefinedDataRangesService : AbstractPrimaryMetaModelService, IPredefinedDataRangesService
    {
        private static readonly IList<PredefinedDataRanges> emptyRangeses = new List<PredefinedDataRanges>().AsReadOnly();

        private Dictionary<Comb, PredefinedDataRanges> idMap;
        private Dictionary<string, List<PredefinedDataRanges>> entityRangeses;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PredefinedDataRanges Get(Comb id)
        {
            return idMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="predefinedDataRanges"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out PredefinedDataRanges predefinedDataRanges)
        {
            return idMap.TryGetValue(id, out predefinedDataRanges);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<PredefinedDataRanges> List(string entityName)
        {
            List<PredefinedDataRanges> rangeses;
            if (entityRangeses.TryGetValue(entityName, out rangeses))
            {
                return rangeses.AsReadOnly();
            }
            return emptyRangeses;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idMap.Values;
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
            idMap = new Dictionary<Comb, PredefinedDataRanges>();
            entityRangeses = new Dictionary<string, List<PredefinedDataRanges>>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, PredefinedDataRanges.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                PredefinedDataRanges predefinedDataRanges = metaItem.Deserialize<PredefinedDataRanges>(kernel);

                try
                {
                    predefinedDataRanges.InternalInitialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(predefinedDataRanges, $"Fail to initialize {nameof(PredefinedDataRanges)}.", ex);
                        continue;
                    }
                    throw;
                }

                idMap.Add(predefinedDataRanges.Id, predefinedDataRanges);

                List<PredefinedDataRanges> rangeses;
                if (!entityRangeses.TryGetValue(predefinedDataRanges.EntityName, out rangeses))
                {
                    entityRangeses.Add(predefinedDataRanges.EntityName, rangeses = new List<PredefinedDataRanges>());
                }
                rangeses.Add(predefinedDataRanges);
            }

            return result;
        }
    }
}
