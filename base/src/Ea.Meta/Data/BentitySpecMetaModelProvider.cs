using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentitySpecMetaModelProvider: AbstractPrimaryMetaModelProvider<BentitySpec>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentitySpecMetaModelProvider()
            : base(BentitySpec.META_PATH_ROOT, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IBentitySpecService); }
        }
    }
}
