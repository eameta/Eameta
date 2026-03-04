using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class OperationMetaModelProvider : AbstractPrimaryMetaModelProvider<Operation>
    {
        /// <summary>
        /// 
        /// </summary>
        public OperationMetaModelProvider()
            : base(Operation.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 3)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof (IOperationService); }
        }
    }
}