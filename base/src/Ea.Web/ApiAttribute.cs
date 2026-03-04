using Ea.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class ApiAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="method"></param>
        /// <param name="inputType">输入类型</param>
        /// <param name="outputType">输出类型</param>
        public ApiAttribute(WebRequestMethod method, Type inputType, Type outputType)
        {
            Method = method;
            InputType = inputType;
            OutputType = outputType;
        }

        /// <summary>
        /// 请求方式
        /// </summary>
        public WebRequestMethod Method
        {
            get;
        }

        /// <summary>
        /// 输入类型
        /// </summary>
        public Type InputType
        {
            get;
        }

        /// <summary>
        /// 输出类型
        /// </summary>
        public Type OutputType
        {
            get;
        }

        /// <summary>
        /// 输入的Json格式范例获取器类型，必须实现接口<see cref="IKernelGetter"/>
        /// </summary>
        public Type InputJsonGetterType
        {
            get;
            set;
        }

        /// <summary>
        /// 输出的Json格式范例获取器类型，必须实现接口<see cref="IKernelGetter"/>
        /// </summary>
        public Type OutputJsonGetterType
        {
            get;
            set;
        }
    }
}
