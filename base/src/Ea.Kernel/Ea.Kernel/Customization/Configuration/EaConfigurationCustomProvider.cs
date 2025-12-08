using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Customization.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EaConfigurationCustomProvider : CustomProvider<EaConfigurationCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        public EaConfigurationCustomProvider() : base(EaConfigurationManager.CONFIGURATION_PATH, CustomItemRange.Self)
        {
        }
    }
}
