using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ModuleGroupMetaModelProvider : AbstractPrimaryMetaModelProvider<ModuleGroup>
    {
        /// <summary>
        /// 
        /// </summary>
        public ModuleGroupMetaModelProvider()
            : base(ModuleGroup.META_PATH_ROOT, true, MetaSearchDepth.Children, 0)
        {
        }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        public override Type ServiceType
        {
            get { return typeof(IModuleGroupService); }
        }
    }
}
