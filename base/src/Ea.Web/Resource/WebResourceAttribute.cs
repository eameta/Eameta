using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public abstract class WebResourceAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="contentType"></param>
        /// <param name="readerType"></param>
        /// <param name="isVirtual"></param>
        public WebResourceAttribute(string resourceName, string contentType, Type readerType, bool isVirtual)
        {
            ResourceName = resourceName;
            ContentType = contentType;
            ReaderType = readerType;
            IsVirtual = isVirtual;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ResourceName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ContentType
        {
            get;
        }

        /// <summary>
        /// 资源读取器类型，实现 <see cref="IResourceReader"/> 接口。
        /// </summary>
        public Type ReaderType
        {
            get;
        }

        /// <summary>
        /// 是否为虚拟资源（虚拟资源内容为运行时产生）
        /// </summary>
        public bool IsVirtual
        {
            get;
        }
    }
}
