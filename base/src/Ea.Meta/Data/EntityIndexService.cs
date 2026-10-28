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
using System.Diagnostics;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IEntityIndexService))]
    sealed class EntityIndexService : AbstractPrimaryMetaModelService, IEntityIndexService
    {
        private readonly IList<EntityIndex> emptyIndexes = new List<EntityIndex>().AsReadOnly();

        private Dictionary<string, EntityIndex> nameIndexes;
        private Dictionary<Comb, EntityIndex> idIndexes;
        private Dictionary<string, List<EntityIndex>> entityIndexes;

        // 未检查索引
        private Stack<EntityIndex> uncheckeds;
        // 未检查表（用于删除索引）
        private Stack<string> unckeckedEntities;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        internal bool TryPopUnchecked(out EntityIndex entityIndex)
        {
            return uncheckeds.TryPop(out entityIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        internal bool TryPopUncheckedEntity(out string entityName)
        {
            return unckeckedEntities.TryPop(out entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public IList<EntityIndex> GetAllByEntity(string entityName)
        {
            List<EntityIndex> results;
            if (entityIndexes.TryGetValue(entityName, out results))
            {
                return results.AsReadOnly();
            }
            return emptyIndexes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<string> GetEntities()
        {
            return entityIndexes.Keys;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        public bool IsDuplicate(EntityIndex entityIndex)
        {
            ArgumentValidation.CheckNull(nameof(entityIndex), entityIndex);
            ArgumentValidation.CheckEmpty($"{nameof(entityIndex)}.{nameof(entityIndex.PhysicalName)}", entityIndex.PhysicalName);
            if (nameIndexes.TryGetValue(entityIndex.PhysicalName, out EntityIndex existed))
            {
                return existed.Id != entityIndex.Id;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public EntityIndex Get(Comb id)
        {
            try
            {
                return idIndexes[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new MetaException($"Not found EntityIndex by id {id}.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return nameIndexes.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            idIndexes = new Dictionary<Comb, EntityIndex>();
            nameIndexes = new Dictionary<string, EntityIndex>();
            entityIndexes = new Dictionary<string, List<EntityIndex>>();
            uncheckeds = new Stack<EntityIndex>();
            unckeckedEntities = new Stack<string>();

            // 先增加自动索引
            foreach(IEntityIndexProvider provider in runningContext.Kernel.Extension.CreateInstances<IEntityIndexProvider>())
            {
                foreach(EntityIndex entityIndex in provider.GetAll(runningContext))
                {
                    AddEntityIndex(runningContext, entityIndex, ref result);
                }
            }

            // 自定义索引
            foreach (EntityIndex entityIndex in MetaUtil.GetAllEvery<EntityIndex>(runningContext, EntityIndex.META_PATH_ROOT, MetaSearchDepth.Descendant, true))
            {
                AddEntityIndex(runningContext, entityIndex, ref result);
            }

            foreach(string entityName in entityIndexes.Keys)
            {
                unckeckedEntities.Push(entityName);
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityIndex"></param>
        /// <param name="result"></param>
        private void AddEntityIndex(IRunningContext runningContext, EntityIndex entityIndex, ref string result)
        {
            try
            {
                ((IPrimaryMetaModel)entityIndex).Initialize(runningContext);
            }
            catch (Exception ex)
            {
                if (runningContext.Kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(entityIndex, ex);
                }
                else
                {
                    throw;
                }
            }

            if (nameIndexes.TryGetValue(entityIndex.PhysicalName, out EntityIndex existed))
            {
                if (existed.IsAutoModel)
                {
                    // 非自动生成的索引重复时，建议删除
                    Logger.Warn(entityIndex, $"索引重复，建议删除：{entityIndex.Inspect()}");
                    entityIndex.ModelComment = "与自动索引重复，建议删除";
                    nameIndexes.Remove(entityIndex.PhysicalName);
                }
            }

            nameIndexes.Add(entityIndex.PhysicalName, entityIndex);
            if (!entityIndex.IsAutoModel)
            {
                idIndexes.Add(entityIndex.Id, entityIndex);
            }
            CUtil.EnsureList<string, EntityIndex>(entityIndexes, entityIndex.EntityName).Add(entityIndex);
            uncheckeds.Push(entityIndex);
        }
    }
}
