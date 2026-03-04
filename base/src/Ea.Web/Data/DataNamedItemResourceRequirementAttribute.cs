using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class DataNamedItemResourceRequirementAttribute : AbstractDataResourceItemRequirementAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        public DataNamedItemResourceRequirementAttribute(Type type, string name)
            : base(false, type, name, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="itemKey"></param>
        public DataNamedItemResourceRequirementAttribute(Type type, string name, string itemKey)
            : base(false, type, name, itemKey)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        /// <param name="name"></param>
        public DataNamedItemResourceRequirementAttribute(bool multi, Type type, string name)
            : base(multi, type, name, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="itemKey"></param>
        public DataNamedItemResourceRequirementAttribute(bool multi, Type type, string name, string itemKey)
            : base(multi, type, name, itemKey)
        {
        }
    }
}
