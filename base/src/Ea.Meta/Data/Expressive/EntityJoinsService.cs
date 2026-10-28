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

using Ea.Meta;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IEntityJoinsService), typeof(IEntityService))]
    sealed class EntityJoinsService : AbstractPrimaryMetaModelService, IEntityJoinsService
    {
        private Dictionary<string, EntityJoins> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public EntityJoins Get(string entityName)
        {
            return dictionary[entityName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entityJoins"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out EntityJoins entityJoins)
        {
            return dictionary.TryGetValue(entityName, out entityJoins);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return dictionary.Values;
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
            dictionary = new Dictionary<string, EntityJoins>();
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, EntityJoins.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                EntityJoins entityJoins = metaItem.Deserialize<EntityJoins>(kernel);
                try
                {
                    ((IPrimaryMetaModel)entityJoins).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(entityJoins, "Fail to initialize EntityJoins.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(entityJoins.EntityName, entityJoins);
            }

            // 补齐缺少的
            foreach(Entity entity in runningContext.Service<IEntityService>().Configurator.Entities)
            {
                if (!dictionary.ContainsKey(entity.Name))
                {
                    EntityJoins entityJoins;
                    dictionary.Add(entity.Name, entityJoins = new EntityJoins() { EntityName = entity.Name });
                    ((IPrimaryMetaModel)entityJoins).Initialize(runningContext);
                }
            }

            return result;
        }
    }
}
