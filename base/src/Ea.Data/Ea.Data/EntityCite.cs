using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class EntityCite: EntityItem
    {
        /// <summary>
        /// 跳过引用检查
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool SkipCitingCheck
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool HasTarget(string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return HasTargetImpl(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected abstract bool HasTargetImpl(string entityName);
    }
}
