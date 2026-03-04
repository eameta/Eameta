using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EntityIndexMetaModelProvider: AbstractPrimaryMetaModelProvider<EntityIndex>
    {
        /// <summary>
        /// 
        /// </summary>
        public EntityIndexMetaModelProvider()
            : base(EntityIndex.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 4)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IEntityIndexService); }
        }
    }
}
