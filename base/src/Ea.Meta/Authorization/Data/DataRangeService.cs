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
    [ServiceAttribute(typeof(IDataRangeService), new Type[]{typeof(IBentityService)})]
    sealed class DataRangeService : AbstractPrimaryMetaModelService, IDataRangeService
    {
        private static readonly IList<DataRange> emptyRanges = new List<DataRange>().AsReadOnly();

        private Dictionary<Comb, DataRange> idMap;
        private Dictionary<string, List<DataRange>> entityRanges;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DataRange Get(Comb id)
        {
            return idMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataRange"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out DataRange dataRange)
        {
            return idMap.TryGetValue(id, out dataRange);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<DataRange> List(string entityName)
        {
            List<DataRange> ranges;
            if (entityRanges.TryGetValue(entityName, out ranges))
            {
                return ranges.AsReadOnly();
            }
            return emptyRanges;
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
            idMap = new Dictionary<Comb, DataRange>();
            entityRanges = new Dictionary<string, List<DataRange>>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, DataRange.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                DataRange dataRange = metaItem.Deserialize<DataRange>(kernel);

                try
                {
                    dataRange.InternalInitialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(dataRange, $"Fail to initialize {nameof(DataRange)}.", ex);
                        continue;
                    }
                    throw;
                }

                idMap.Add(dataRange.Id, dataRange);

                List<DataRange> ranges;
                if (!entityRanges.TryGetValue(dataRange.EntityName, out ranges))
                {
                    entityRanges.Add(dataRange.EntityName, ranges = new List<DataRange>());
                }
                ranges.Add(dataRange);
            }

            return result;
        }
    }
}
