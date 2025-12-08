using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 类型短名称特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
    public sealed class TypeAbbreviationAttribute: Attribute
    {
        private readonly string abbr;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="abbr"></param>
        public TypeAbbreviationAttribute(string abbr)
        {
            this.abbr = abbr;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Abbr
        {
            get { return abbr; }
        }
    }
}
