using System;
using Ea.Properties;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class MetaStorageManager
    {
        private readonly IMetaStorage[] storages;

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
