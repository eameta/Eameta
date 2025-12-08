using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class XmlEnumerableAttribute: Attribute
    {
        private readonly Type type;
        private readonly bool inherit;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public XmlEnumerableAttribute( Type type )
            : this( type, false )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="inherit"></param>
        public XmlEnumerableAttribute( Type type, bool inherit )
        {
            this.type = type;
            this.inherit = inherit;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// ÊÇ·ñ°üº¬¼Ì³ÐÀà
        /// </summary>
        public bool Inherit
        {
            get { return inherit; }
        }
    }
}
