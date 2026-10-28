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

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IEntityTagService))]
    sealed class EntityTagService : AbstractPrimaryMetaModelService, IEntityTagService
    {
        private Dictionary<string, EntityTag> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        public EntityTag Get(string tagName)
        {
            return dictionary[tagName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="entityTag"></param>
        /// <returns></returns>
        public bool TryGet(string tagName, out EntityTag entityTag)
        {
            return dictionary.TryGetValue(tagName, out entityTag);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<EntityTag> GetAll()
        {
            return dictionary.Values;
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
            dictionary = new Dictionary<string, EntityTag>();
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, EntityTag.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                EntityTag entityTag = metaItem.Deserialize<EntityTag>(kernel);
                try
                {
                    ((IPrimaryMetaModel)entityTag).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(entityTag, "初始化EntityTag时发生错误。", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(entityTag.Name, entityTag);
            }

            return result;
        }
    }
}
