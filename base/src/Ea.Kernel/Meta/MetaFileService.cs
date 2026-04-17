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
using System.IO;
using Ea.Properties;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IMetaFileService))]
    sealed class MetaFileService : AbstractPrimaryMetaModelService, IMetaFileService
    {
        private Dictionary<Comb, MetaFile> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MetaFile GetFile(Comb id)
        {
            try
            {
                return dictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new MetaFileException(Formatter.String(Resources.Ex_Ea_Meta_MetaFileService_NotFoundById, id), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out MetaFile file)
        {
            return dictionary.TryGetValue(id, out file);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<MetaFile> Files
        {
            get { return dictionary.Values; }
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
        /// 缓存
        /// </summary>
        public MetaFileCache Cache
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;

            string objectPoolKey = "MetaFile.ldb";
            Cache = (MetaFileCache)kernel.ObjectPool.EnsureGet(objectPoolKey, () => new MetaFileCache(Path.Combine(runningContext.Kernel.Properties.EraConfigDirectory, objectPoolKey)));

            dictionary = new Dictionary<Comb, MetaFile>();
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, MetaFile.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                MetaFile metaFile = metaItem.Deserialize<MetaFile>(kernel);
                dictionary.Add(metaFile.Id, metaFile);
            }
        }
    }
}
