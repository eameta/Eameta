using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 指明页面的异常返回处理
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class ResponseExceptionAttribute : Attribute
    {
        /// <summary>
        /// 指明页面的异常返回处理
        /// </summary>
        /// <param name="handlerType"></param>
        public ResponseExceptionAttribute(Type handlerType)
        {
            HandlerType = handlerType;
        }

        /// <summary>
        /// 响应内容模式
        /// </summary>
        public Type HandlerType
        {
            get;
        }
    }
}
