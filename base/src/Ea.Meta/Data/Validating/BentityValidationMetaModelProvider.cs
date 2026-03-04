using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityValidationMetaModelProvider : AbstractPrimaryMetaModelProvider<BentityValidation>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityValidationMetaModelProvider()
            : base(BentityValidation.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 4)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof (IBentityValidationService); }
        }
    }
}