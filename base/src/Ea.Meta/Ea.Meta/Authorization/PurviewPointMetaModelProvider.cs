using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class PurviewPointMetaModelProvider : AbstractPrimaryMetaModelProvider<PurviewPoint>
    {
        /// <summary>
        /// 
        /// </summary>
        public PurviewPointMetaModelProvider()
            : base(PurviewPoint.META_PATH_ROOT, true, MetaSearchDepth.Children, 3)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IPurviewPointService); }
        }
    }
}