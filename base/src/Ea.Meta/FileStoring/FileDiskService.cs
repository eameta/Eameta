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
using Ea.Meta;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IFileDiskService))]
    sealed class FileDiskService : AbstractPrimaryMetaModelService, IFileDiskService
    {
        private Dictionary<int, FileDisk> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public FileDisk Get(int key)
        {
            ArgumentValidation.CheckRange(nameof(key), key, 0, Int32.MaxValue);
            if (key == 0) return FileDisk.Default;
            try
            {
                return dictionary[key];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(String.Format("Not found FileDisk by key \"{0}\".", key), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="fileDisk"></param>
        /// <returns></returns>
        public bool TryGet(int key, out FileDisk fileDisk)
        {
            if (key == 0)
            {
                fileDisk = FileDisk.Default;
                return true;
            }
            return dictionary.TryGetValue(key, out fileDisk);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<FileDisk> FileDisks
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
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetNewKey()
        {
            int max = 0;
            foreach(FileDisk disk in dictionary.Values)
            {
                if (max < disk.Key)
                {
                    max = disk.Key;
                }
            }
            return max + 1;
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
            dictionary = new Dictionary<int, FileDisk>();

            foreach(FileDisk fileDisk in MetaUtil.GetAllEvery<FileDisk>(runningContext, FileDisk.META_PATH_ROOT, MetaSearchDepth.Children, true))
            {
                try
                {
                    ((IPrimaryMetaModel)fileDisk).Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(fileDisk, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }
                dictionary.Add(fileDisk.Key, fileDisk);
            }

            return result;
        }
    }
}
