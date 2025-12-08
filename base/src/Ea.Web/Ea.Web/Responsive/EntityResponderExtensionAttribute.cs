using System;
using System.Threading;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class EntityResponderExtensionAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        public NullableBoolean HasId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public NullableBoolean IsView
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public NullableBoolean IsTable
        {
            get;
            set;
        }
    }
}
