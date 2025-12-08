using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Web.Data.Appearance
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BfieldAppearanceMetaModelProvider : AbstractPrimaryMetaModelProvider<BfieldAppearance>
    {
        /// <summary>
        /// 
        /// </summary>
        public BfieldAppearanceMetaModelProvider()
            : base(BfieldAppearance.META_PATH, true, MetaSearchDepth.Descendant, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof (IBfieldAppearanceService); }
        }
    }
}