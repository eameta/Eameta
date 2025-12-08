using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityIntercomputationMetaModelProvider : AbstractPrimaryMetaModelProvider<AbstractBentityIntercomputation>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityIntercomputationMetaModelProvider()
            : base(AbstractBentityIntercomputation.META_PATH, true, MetaSearchDepth.Descendant, 5)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IBentityIntercomputationService); }
        }
    }
}
