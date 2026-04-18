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

using System.Collections;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IEntityService), typeof(IEntityTagService))]
    sealed class EntityService : AbstractPrimaryMetaModelService, IEntityService
    {
        private EntityConfigurator configurator;

        /// <summary>
        /// 
        /// </summary>
        public EntityConfigurator Configurator
        {
            get { return configurator; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        public Entity Get(int sn)
        {
            return configurator.Get(sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public Entity Get(string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return Configurator.Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out Entity entity)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return Configurator.TryGet(entityName, out entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return configurator.Entities;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            List<Entity> entities = new List<Entity>();
            foreach (Entity entity in MetaUtil.GetAllEvery<Entity>(runningContext, Entity.META_PATH_ROOT, MetaSearchDepth.Children, true))
            {
                entities.Add(entity);
            }

            configurator = new EntityConfigurator(runningContext, DataConfigurationSection.GetCurrent(), entities, true, true);
            // 表定义变化会导致缓存的数据异常，所以这里应该清空缓存数据
            runningContext.Kernel.DataCache.Clear();
        }
    }
}
