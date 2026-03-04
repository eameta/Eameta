using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class BfieldAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="category"></param>
        public BfieldAttribute(BfieldCategory category)
        {
            Category = category;
        }

        /// <summary>
        /// 
        /// </summary>
        public BfieldCategory Category
        {
            get;
        }

        /// <summary>
        /// 排它的（即一个表中只能有一个这样的字段）
        /// </summary>
        public bool IsExclusive
        {
            get;
            set;
        }
    }
}
