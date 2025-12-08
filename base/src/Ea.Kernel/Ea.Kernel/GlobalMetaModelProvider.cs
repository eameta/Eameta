using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    sealed class GlobalMetaModelProvider : AbstractSingletonMetaModelProvider<Global, IGlobalService>
    {
        /// <summary>
        /// 
        /// </summary>
        public GlobalMetaModelProvider()
            : base(Global.META_PATH)
        {
        }
    }
}
