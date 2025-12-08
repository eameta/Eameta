using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 指明页面使用的响应者类型
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class ResponderExtensionAttribute: Attribute
    {
        private readonly Type extensionType;

        /// <summary>
        /// 指明页面使用的响应者类型
        /// </summary>
        /// <param name="extensionType"></param>
        public ResponderExtensionAttribute(Type extensionType)
        {
            this.extensionType = extensionType;
        }

        /// <summary>
        /// 扩展类型
        /// </summary>
        public Type ExtensionType
        {
            get { return extensionType; }
        }

        /// <summary>
        /// 分类
        /// </summary>
        public ResponderCategory Category
        {
            get;
            set;
        }
    }
}
