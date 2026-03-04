using System;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class XmlIgnoreValueAttribute : Attribute
    {
        private readonly object value;

        /// <summary>
        /// 动态条件忽略相关属性
        /// </summary>
        /// <param name="value"></param>
        public XmlIgnoreValueAttribute(object value)
        {
            this.value = value;
        }

        /// <summary>
        /// 等于本值时忽略本属性
        /// </summary>
        public object Value
        {
            get { return value; }
        }
    }
}