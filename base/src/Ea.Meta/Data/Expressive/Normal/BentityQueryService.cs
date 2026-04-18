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
using Ea.Meta;

namespace Ea.Data.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityQueryService), typeof(IBentityService))]
    sealed class BentityQueryService : AbstractPrimaryMetaModelService, IBentityQueryService
    {
        private IDictionary<string, BentityQuery> nameMap;
        private Dictionary<Comb, QueryItem> idItemMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public BentityQuery Get(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return nameMap[entityName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out BentityQuery bentityQuery)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return nameMap.TryGetValue(entityName, out bentityQuery);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public QueryItem GetItem(Comb id)
        {
            return idItemMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return nameMap.Values;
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
            nameMap = new Dictionary<string, BentityQuery>();
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, BentityQuery.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                BentityQuery bentityQuery = metaItem.Deserialize<BentityQuery>(kernel);
                try
                {
                    ((IPrimaryMetaModel)bentityQuery).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(bentityQuery, "Fail to initialize BentityQuery.", ex);
                        continue;
                    }
                    throw;
                }
                nameMap.Add(bentityQuery.EntityName, bentityQuery);
            }

            // 自动生成表查询
            foreach(Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                if (!nameMap.ContainsKey(bentity.EntityName))
                {
                    BentityQuery bentityQuery = new () { EntityName = bentity.EntityName };
                    ((IPrimaryMetaModel)bentityQuery).Initialize(runningContext);
                    nameMap.Add(bentityQuery.EntityName, bentityQuery);
                }
            }

            idItemMap = new Dictionary<Comb, QueryItem>();
            foreach(BentityQuery bentityQuery in nameMap.Values)
            {
                foreach(QueryItem queryItem in bentityQuery.Items)
                {
                    idItemMap.Add(queryItem.Id, queryItem);
                }
            }

            return result;
        }
    }
}
