using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EntityTagMetaModelProvider : AbstractPrimaryMetaModelProvider<EntityTag>
    {
        /// <summary>
        /// 
        /// </summary>
        public EntityTagMetaModelProvider()
            : base(EntityTag.META_PATH_ROOT, true, Meta.MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IEntityTagService); }
        }
    }
}
