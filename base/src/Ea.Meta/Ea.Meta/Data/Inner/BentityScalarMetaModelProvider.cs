using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityScalarMetaModelProvider : AbstractPrimaryMetaModelProvider<BentityScalar>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityScalarMetaModelProvider()
            : base(BentityScalar.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 3)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof (IBentityScalarService); }
        }
    }
}