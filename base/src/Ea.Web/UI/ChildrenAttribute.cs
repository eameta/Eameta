using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public sealed class ChildrenAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        public ChildrenAttribute()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="inherited"></param>
        public ChildrenAttribute(Type type, bool inherited)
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

        /// <summary>
        /// 是否为重复式控件的容器（即容器内的控件可能重复多次）
        /// </summary>
        public bool Repeatable
        {
            get;
            set;
        }

        /// <summary>
        /// 是否为默认（属性类子控件时有效，作为默认插入点）
        /// </summary>
        public bool IsDefault
        {
            get;
            set;
        }
    }
}
