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
using System.IO;
using Ea.Properties;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class MetaStorageManager: IDisposable
    {
        private readonly IMetaStorage[] storages;
        private readonly MetaDesigningCache designingCache;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private MetaStorageManager(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            storages = new IMetaStorage[(int) MetaStoreType.Implement + 1];
            foreach (IMetaStorage storage in kernel.Extension.CreateInstances<IMetaStorage>(AddinTypes.None))
            {
                storages[(int) storage.Type] = storage;
            }

            // 设计时缓存
            try
            {
                designingCache = new MetaDesigningCache(Path.Combine(kernel.Properties.EraConfigDirectory, "MetaDesigning.ldb"));
            }
            catch (IOException)
            {
                // 文件被锁，改用另一个文件名，避开被锁的文件
                designingCache = new MetaDesigningCache(Path.Combine(kernel.Properties.EraConfigDirectory, $"MetaDesigning_{Environment.ProcessId}.ldb"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaDesigningCache DesigningCache
        {
            get => designingCache;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <returns></returns>
        public IMetaStorage Get(MetaStoreType storeType)
        {
            if (storeType == MetaStoreType.None)
            {
                throw new MetaException(Resources.Ex_Ea_Meta_MetaStorageManager_NoneStoreType);
            }

            try
            {
                return storages[(int) storeType];
            }
            catch(IndexOutOfRangeException ex)
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_Meta_MetaStorageManager_UnexceptedStoreType, storeType), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            designingCache?.Dispose();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static MetaStorageManager GetManager(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
// ReSharper disable RedundantTypeArgumentsOfMethod
            return kernel.ObjectPool.GetSingleton<MetaStorageManager>(delegate { return new MetaStorageManager(kernel); });
// ReSharper restore RedundantTypeArgumentsOfMethod
        }
    }
}
