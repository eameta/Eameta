using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class SpecialParentAttribute: Attribute
    {
        /// <summary>
        /// 无任何父控件（只能为根控件）
        /// </summary>
        public SpecialParentAttribute()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="inherited"></param>
        public SpecialParentAttribute(Type type, bool inherited)
        {
            Type = type;
            Inherited = inherited;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Inherited
        {
            get;
        }
    }
}
