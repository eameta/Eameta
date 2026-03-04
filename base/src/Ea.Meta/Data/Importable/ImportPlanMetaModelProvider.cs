using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ImportPlanMetaModelProvider: AbstractPrimaryMetaModelProvider<ImportPlan>
    {
        /// <summary>
        /// 
        /// </summary>
        public ImportPlanMetaModelProvider()
            : base(ImportPlan.META_PATH, true, MetaSearchDepth.Descendant, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(ImportPlanService); }
        }
    }
}
