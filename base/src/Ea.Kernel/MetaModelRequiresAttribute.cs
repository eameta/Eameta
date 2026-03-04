using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class MetaModelRequiresAttribute: Attribute
    {
        private readonly Type[] modelTypes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelTypes">依赖模型类型数组，注意这里必须是主模型，不能是二级模型，因为二级模型无法按类型查找。</param>
        public MetaModelRequiresAttribute(params Type[] modelTypes)
        {
            this.modelTypes = modelTypes;
        }

        /// <summary>
        /// 依赖模型类型数组，注意这里必须是主模型（或主模型的派生类型），不能是二级模型，因为二级模型无法按类型查找。
        /// </summary>
        public Type[] ModelTypes
        {
            get { return modelTypes; }
        }
    }
}
