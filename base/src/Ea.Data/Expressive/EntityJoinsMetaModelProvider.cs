using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EntityJoinsMetaModelProvider : AbstractPrimaryMetaModelProvider<EntityJoins>
    {
        /// <summary>
        /// 
        /// </summary>
        public EntityJoinsMetaModelProvider()
            : base(EntityJoins.META_PATH_ROOT, true, Meta.MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IEntityJoinsService); }
        }
    }
}
