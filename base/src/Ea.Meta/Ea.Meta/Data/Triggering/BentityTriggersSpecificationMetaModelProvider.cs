using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityTriggersSpecificationMetaModelProvider : AbstractPrimaryMetaModelProvider<BentityTriggersSpecification>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityTriggersSpecificationMetaModelProvider()
            : base(BentityTriggersSpecification.META_PATH_ROOT, true, MetaSearchDepth.Children, 3)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof (IBentityTriggersSpecificationService); }
        }
    }
}