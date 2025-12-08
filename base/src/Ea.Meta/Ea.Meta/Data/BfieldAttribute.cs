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
    }
}
