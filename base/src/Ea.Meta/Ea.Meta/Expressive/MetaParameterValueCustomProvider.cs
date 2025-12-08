using Ea.Customization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MetaParameterValueCustomProvider : CustomProvider<MetaParameterValueCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaParameterValueCustomProvider(): base(MetaParameterValueCustom.PATH, CustomItemRange.Children)
        {
        }
    }
}
