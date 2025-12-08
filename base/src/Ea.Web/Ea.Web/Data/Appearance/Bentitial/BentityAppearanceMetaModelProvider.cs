using System;
using System.Collections;
using Ea.Meta;
using Ea.Web.Data.Appearance;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityAppearanceMetaModelProvider: AbstractPrimaryMetaModelProvider<BentityAppearance>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceMetaModelProvider()
            : base(BentityAppearance.META_PATH, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IBentityAppearanceService); }
        }
    }
}
