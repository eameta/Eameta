using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    class MetaCssItemMetaModelProvider: AbstractPrimaryMetaModelProvider<MetaCssItem>
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaCssItemMetaModelProvider()
            : base(MetaCssItem.META_PATH_ROOT, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IMetaCssItemService); }
        }
    }
}
