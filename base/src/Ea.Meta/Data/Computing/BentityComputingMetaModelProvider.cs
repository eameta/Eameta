using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data.Computing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityComputingMetaModelProvider: AbstractPrimaryMetaModelProvider<BentityComputing>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityComputingMetaModelProvider()
            : base(BentityComputing.META_PATH, true, MetaSearchDepth.Descendant, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IBentityComputingService); }
        }
    }
}
