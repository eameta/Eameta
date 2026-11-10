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
using System.Collections.Generic;
using System.Reflection;
using Ea.Data;
using Ea.Meta;

namespace Ea.Confluences
{
    /// <summary>
    /// 汇合定义服务：从元数据载入 <see cref="Confluence"/>，并为没有定义的可写表补空定义。
    /// </summary>
    [Service(typeof(IConfluenceService), typeof(IBentityService))]
    internal sealed class ConfluenceService : AbstractService, IConfluenceService
    {
        private static readonly ILogger logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Dictionary<string, Confluence> dictionary
            = new Dictionary<string, Confluence>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);
            this.Reload(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public Confluence Get(string entityName)
        {
            Confluence confluence;
            if (this.TryGet(entityName, out confluence))
            {
                return confluence;
            }

            // 没有定义时返回空定义：调用方无需判空
            return new Confluence { TargetEntityName = entityName };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="confluence"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out Confluence confluence)
        {
            if (string.IsNullOrEmpty(entityName))
            {
                confluence = null;
                return false;
            }

            return this.dictionary.TryGetValue(entityName, out confluence);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<Confluence> GetAll()
        {
            return this.dictionary.Values;
        }

        /// <summary>
        /// 全部模型（供元模型提供器取用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public System.Collections.IEnumerable GetModels(IRunningContext runningContext)
        {
            return this.dictionary.Values;
        }

        /// <summary>
        /// 按元模型路径取模型（供元模型提供器取用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            if (!string.IsNullOrEmpty(path))
            {
                foreach (Confluence confluence in this.dictionary.Values)
                {
                    if (string.Equals(confluence.MetaPath, path, StringComparison.OrdinalIgnoreCase))
                    {
                        model = confluence;
                        return true;
                    }
                }
            }

            model = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Reload(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            Dictionary<string, Confluence> loaded
                = new Dictionary<string, Confluence>(StringComparer.OrdinalIgnoreCase);

            foreach (MetaItem item in MetaUtil.GetAllEvery(
                         runningContext, Confluence.DEFINITION_ROOT, MetaSearchDepth.Children, false, false))
            {
                try
                {
                    Confluence confluence = item.Deserialize<Confluence>(runningContext.Kernel);
                    ((IPrimaryMetaModel)confluence).Initialize(runningContext);

                    if (string.IsNullOrEmpty(confluence.TargetEntityName))
                    {
                        logger.Info("载入汇合定义失败：定义未指定目标表。路径：" + item.Path);
                        continue;
                    }

                    loaded[confluence.TargetEntityName] = confluence;
                }
                catch (Exception ex)
                {
                    logger.Error("载入汇合定义失败。路径：" + item.Path, ex);
                }
            }

            // 为没有定义的写表补空定义，保证 Get 永不抛异常
            foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                if (loaded.ContainsKey(bentity.EntityName) || !bentity.Entity.Writable)
                {
                    continue;
                }

                try
                {
                    Confluence empty = new Confluence { TargetEntityName = bentity.EntityName };
                    ((IPrimaryMetaModel)empty).Initialize(runningContext);
                    loaded[empty.TargetEntityName] = empty;
                }
                catch (Exception ex)
                {
                    logger.Error("构造空汇合定义失败。表：" + bentity.EntityName, ex);
                }
            }

            this.dictionary = loaded;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="confluence"></param>
        public void Save(IRunningContext runningContext, Confluence confluence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(confluence), confluence);

            if (string.IsNullOrEmpty(confluence.TargetEntityName))
            {
                throw new ConfluenceException("汇合定义未指定目标表，无法保存。");
            }

            runningContext.Transact(
                "保存汇合定义：" + confluence.TargetEntityName,
                MetaUtil.CreateSetCommand(confluence));

            this.Reload(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        public void EnsureSaved(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (string.IsNullOrEmpty(entityName))
            {
                throw new ConfluenceException("创建汇合定义时未指定目标表。");
            }

            Confluence existing;
            if (this.TryGet(entityName, out existing) && existing.IsValidDefinition)
            {
                return;
            }

            this.Save(runningContext, new Confluence { TargetEntityName = entityName });
        }
    }
}
