using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 标明当前控件的上级控件类型（包括直接上级和间接上级）
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public sealed class DescendantOfAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">上级控件类型</param>
        public DescendantOfAttribute(Type type)
        {
            Type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get;
        }
    }
}
