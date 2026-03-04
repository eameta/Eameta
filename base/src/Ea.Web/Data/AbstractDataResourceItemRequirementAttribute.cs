using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDataResourceItemRequirementAttribute: Attribute
    {
        private readonly bool multi;
        private readonly Type type;
        private readonly string name;
        private readonly string itemKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="itemKey"></param>
        protected AbstractDataResourceItemRequirementAttribute(bool multi, Type type, string name, string itemKey)
        {
            this.multi = multi;
            this.type = type;
            this.name = name;
            this.itemKey = itemKey;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Multi
        {
            get { return multi; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ItemKey
        {
            get { return itemKey; }
        }
    }
}
