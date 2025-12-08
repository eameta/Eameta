using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace Ea.Web.Script
{
    /// <summary>
    /// 控件样式特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class CssAttribute : Attribute
    {
        /// <summary>
        /// 控件脚本特征
        /// </summary>
        /// <param name="resourceName"></param>
        public CssAttribute(string resourceName)
        {
            ResourceName = resourceName;
        }

        /// <summary>
        /// 资源名称
        /// </summary>
        public string ResourceName
        {
            get;
        }
    }
}