using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BasicMetaStorage: AbstractMetaStorage
    {
        /// <summary>
        /// 
        /// </summary>
        public override MetaStoreType Type
        {
            get { return MetaStoreType.Basic; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal override AbstractMetaAccessObject GetMao(IRunningContext runningContext)
        {
            return runningContext.Actuator<BasicMetaAccessObject>();
        }
    }
}
