using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class DataItemResourceRequirementAttribute : AbstractDataResourceItemRequirementAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public DataItemResourceRequirementAttribute(Type type) : base(false, type, null, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        public DataItemResourceRequirementAttribute(Type type, string itemKey) : base(false, type, null, itemKey)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        public DataItemResourceRequirementAttribute(bool multi, Type type)
            : base(multi, type, null, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        public DataItemResourceRequirementAttribute(bool multi, Type type, string itemKey)
            : base(multi, type, null, itemKey)
        {
        }
    }
}
