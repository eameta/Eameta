using System;
using System.Threading;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 标记页面对应的操作类型
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class OperationResponderExtensionAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public OperationResponderExtensionAttribute(Type type)
        {
            Type = type;
        }

        /// <summary>
        /// 操作类型
        /// </summary>
        public Type Type
        {
            get;
        }
    }
}
