using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    sealed class AnyCssMetaModelProvider : AbstractPrimaryMetaModelProvider<AnyCss>
    {
        /// <summary>
        /// 
        /// </summary>
        public AnyCssMetaModelProvider()
            : base(AnyCss.META_PATH_ROOT, true, Ea.Meta.MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IAnyCssService); }
        }
    }
}
