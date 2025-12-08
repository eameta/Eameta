using System;
using System.Collections.Generic;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BfieldControlSubtagProvider : AbstractControlSubtagProvider<BfieldControlTag>
    {
        /// <summary>
        /// 
        /// </summary>
        public override ControlTag Tag => ControlTag.Field;
    }
}
