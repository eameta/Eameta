using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DxlSampleMetaModelProvider : AbstractPrimaryMetaModelProvider<DxlSample>
    {
        /// <summary>
        /// 
        /// </summary>
        public DxlSampleMetaModelProvider()
            : base(DxlSample.META_PATH, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IDxlSampleService); }
        }
    }
}
