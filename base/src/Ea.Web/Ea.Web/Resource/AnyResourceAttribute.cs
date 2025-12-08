using System;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
    public class AnyResourceAttribute : WebResourceAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        public AnyResourceAttribute(string resourceName, string contentType)
            : base(resourceName, contentType, null, false)
        {
        }
    }
}