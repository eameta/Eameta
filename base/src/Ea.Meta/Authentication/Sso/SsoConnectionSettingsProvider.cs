using Ea.Authentication.Sso;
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
    sealed class SsoConnectionSettingsProvider : CustomProvider<SsoConnectionSettings>
    {
        /// <summary>
        /// 
        /// </summary>
        public SsoConnectionSettingsProvider(): base("SsoConnectionSettings", CustomItemRange.Self)
        {
        }
    }
}
