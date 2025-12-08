using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MenuTreeMetaModelProvider: AbstractPrimaryMetaModelProvider<MenuTree>
    {
        /// <summary>
        /// 
        /// </summary>
        public MenuTreeMetaModelProvider()
            : base(MenuTree.META_PATH_ROOT, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IMenuService); }
        }
    }
}
