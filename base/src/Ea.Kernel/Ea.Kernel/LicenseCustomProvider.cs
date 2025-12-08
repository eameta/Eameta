using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ea.Customization;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    sealed class LicenseCustomProvider : CustomProvider<LicenseCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        public LicenseCustomProvider() : base(LicenseCustom.PATH, CustomItemRange.Self)
        {
        }
    }
}
