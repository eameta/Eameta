using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractMetaCommand: AbstractCommand
    {
        private readonly MetaStoreType storeType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        protected AbstractMetaCommand(MetaStoreType storeType)
        {
            Debug.Assert(storeType != MetaStoreType.None);
            this.storeType = storeType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected AbstractMetaAccessObject GetMao()
        {
            return ((AbstractMetaStorage) MetaUtil.GetStorage(Kernel, storeType)).GetMao(RunningContext);
        }
    }
}
