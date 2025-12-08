using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ResponderExtensionMetaModelProvider : AbstractPrimaryMetaModelProvider<ResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        public ResponderExtensionMetaModelProvider()
            : base(ResponderExtension.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IResponderCacheService); }
        }
    }
}
