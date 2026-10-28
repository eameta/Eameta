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

using Ea.Data.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 实体标签管理器
    /// </summary>
    public sealed class EntityTagManager
    {
        private readonly Dictionary<string, IEntityTag> tags = new Dictionary<string, IEntityTag>();
        private readonly Dictionary<string, IList<string>> tagEntityNames = new Dictionary<string, IList<string>>();
        private readonly Dictionary<string, IEntityTag> shortKeys = new Dictionary<string, IEntityTag>();

        /// <summary>
        /// 
        /// </summary>
        internal EntityTagManager()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal EntityTagManager(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
#if DEBUG
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
#endif
            // 代码内嵌的实体标签
            foreach(IEntityTag tag in runningContext.Kernel.Extension.CreateInstances<AbstractEntityTag>())
            {
                Add(tag);
            }

            // 定义的实体标签
            foreach (IEntityTag tag in runningContext.Service<IEntityTagService>().GetModels(runningContext))
            {
                Add(tag);
            }

            Dictionary<string, List<string>> tagEntityNameList = new Dictionary<string, List<string>>();
            foreach (Entity entity in entityConfigurator.Entities)
            {
                if (entity.Tags == null)
                {
                    continue;
                }

                foreach (string tagName in entity.Tags)
                {
                    if (!tags.ContainsKey(tagName))
                    {
                        continue;
                    }

                    List<string> entityNameList;
                    if (!tagEntityNameList.TryGetValue(tagName, out entityNameList))
                    {
                        tagEntityNameList.Add(tagName, entityNameList = new List<string>());
                    }
                    entityNameList.Add(entity.Name);
                }
            }

            foreach(KeyValuePair<string, List<string>> tagPair in tagEntityNameList)
            {
                tagEntityNames.Add(tagPair.Key, tagPair.Value.AsReadOnly());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        private void Add(IEntityTag tag)
        {
            tags.Add(tag.Name, tag);
            if (!string.IsNullOrEmpty(tag.ShortKey))
            {
                shortKeys.Add(tag.ShortKey, tag);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<IEntityTag> Tags
        {
            get { return tags.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public IEntityTag Get(string name)
        {
            ArgumentNullException.ThrowIfNull(name);
            try
            {
                return tags[name];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityTagManager_NotFoundByName, name), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="tag"></param>
        /// <returns></returns>
        public bool TryGet(string name, out IEntityTag tag)
        {
            ArgumentNullException.ThrowIfNull(name);
            return tags.TryGetValue(name, out tag);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        public IEntityTag GetByShortKey(string shortKey)
        {
            ArgumentNullException.ThrowIfNull(shortKey);
            try
            {
                return shortKeys[shortKey];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityTagManager_NotFoundByName, shortKey), ex);
                                                                    
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        public bool ContainsShortKey(string shortKey)
        {
            ArgumentNullException.ThrowIfNull(shortKey);
            return shortKeys.ContainsKey(shortKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagNames"></param>
        /// <returns></returns>
        public List<string> GetEntityNames(params string[] tagNames)
        {
            List<string> results = new List<string>();
            if (tagNames == null || tagNames.Length == 0)
            {
                return results;
            }

            foreach(string tagName in tagNames)
            {
                IList<string> entityNames;
                if (tagEntityNames.TryGetValue(tagName, out entityNames))
                {
                    results.AddRange(entityNames);
                }
            }

            return CUtil.Unique(results);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool Contains(string tagName, string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(tagName), tagName);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            IList<string> entityNames;
            if (tagEntityNames.TryGetValue(tagName, out entityNames))
            {
                return entityNames.Contains(entityName);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagNames"></param>
        /// <returns></returns>
        public string[] GetFull(string[] tagNames)
        {
            if (tagNames == null || tagNames.Length == 0)
            {
                return tagNames;
            }

            List<string> results = new List<string>();
            foreach(string tagName in tagNames)
            {
                AddFull(results, tagName);
            }
            results = CUtil.Unique(results);
            results.Sort();
            return results.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="results"></param>
        /// <param name="tagName"></param>
        private void AddFull(ICollection<string> results, string tagName)
        {
            IEntityTag tag;
            if (!tags.TryGetValue(tagName, out tag))
            {
                return;
            }

            results.Add(tag.Name);
            if (!string.IsNullOrEmpty(tag.Parent))
            {
                AddFull(results, tag.Parent);
            }
        }
    }
}
