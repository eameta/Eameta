using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SpecialMetaStorage: AbstractMetaStorage
    {
        /// <summary>
        /// 
        /// </summary>
        public override MetaStoreType Type
        {
            get { return MetaStoreType.Special; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal override AbstractMetaAccessObject GetMao(IRunningContext runningContext)
        {
            return runningContext.Actuator<SpecialMetaAccessObject>();
        }
    }
}
