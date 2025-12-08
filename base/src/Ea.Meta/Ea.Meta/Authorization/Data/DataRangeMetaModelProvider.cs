using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DataRangeMetaModelProvider : AbstractPrimaryMetaModelProvider<DataRange>
    {
        /// <summary>
        /// 
        /// </summary>
        public DataRangeMetaModelProvider()
            : base(DataRange.META_PATH_ROOT, true, MetaSearchDepth.Descendant, 5)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IDataRangeService); }
        }
    }
}