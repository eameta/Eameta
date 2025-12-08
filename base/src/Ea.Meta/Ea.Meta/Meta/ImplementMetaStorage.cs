using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ImplementMetaStorage: AbstractMetaStorage
    {
        /// <summary>
        /// 
        /// </summary>
        public override MetaStoreType Type
        {
            get { return MetaStoreType.Implement; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal override AbstractMetaAccessObject GetMao(IRunningContext runningContext)
        {
            return runningContext.Actuator<ImplementMetaAccessObject>();
        }
    }
}
