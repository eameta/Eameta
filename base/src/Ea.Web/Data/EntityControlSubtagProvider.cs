using System.Collections.Generic;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EntityControlSubtagProvider : AbstractControlSubtagProvider<EntityControlTag>
    {
        /// <summary>
        /// 
        /// </summary>
        public override ControlTag Tag => ControlTag.Entity;
    }
}
