using System;
using System.Collections;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityMetaModelProvider: AbstractPrimaryMetaModelProvider<Bentity>
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityMetaModelProvider()
            : base(Bentity.META_PATH_ROOT, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IBentityService); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        protected override IMetaModel[] GetCascadingModels(IRunningContext runningContext, Bentity model)
        {
            return new IMetaModel[] { model.Entity };
        }
    }
}
