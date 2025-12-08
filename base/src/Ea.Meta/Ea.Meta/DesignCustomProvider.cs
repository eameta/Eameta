using Ea.Customization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DesignCustomProvider : CustomProvider<DesignCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        public DesignCustomProvider(): base("Design", CustomItemRange.Self)
        {
        }
    }
}
