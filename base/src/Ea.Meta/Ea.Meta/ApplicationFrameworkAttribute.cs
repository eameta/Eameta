using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 在类型上特殊声明所属的应用框架
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class ApplicationFrameworkAttribute: Attribute
    {
        private readonly Type type;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public ApplicationFrameworkAttribute(Type type)
        {
            this.type = type;
        }

        /// <summary>
        /// 所属应用框架类型
        /// </summary>
        public Type Type
        {
            get { return type; }
        }
    }
}
