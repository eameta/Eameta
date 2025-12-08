using System;
using System.Collections;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    sealed class PresenceMetaModelProvider : AbstractPrimaryMetaModelProvider<Presence>
    {
        /// <summary>
        /// 
        /// </summary>
        public PresenceMetaModelProvider()
            : base(PresenceKey.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IPresenceKeyService); }
        }
    }
}
