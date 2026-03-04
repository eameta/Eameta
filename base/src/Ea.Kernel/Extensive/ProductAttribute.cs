using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Extensive
{
    /// <summary>
    /// 产品特征声明
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class ProductAttribute : Attribute
    {
        private readonly object key;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        public ProductAttribute(object key)
        {
            this.key = key;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Key
        {
            get { return key; }
        }
    }
}
