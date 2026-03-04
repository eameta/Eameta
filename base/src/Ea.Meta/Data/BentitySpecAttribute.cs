using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class BentitySpecAttribute: Attribute
    {
        private bool withoutIdentifier;

        /// <summary>
        /// 无主键字段
        /// </summary>
        public bool WithoutIdentifier
        {
            get { return withoutIdentifier; }
            set { withoutIdentifier = value; }
        }
    }
}
