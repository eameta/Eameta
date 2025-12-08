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
    sealed class ApplicationCustomProvider: CustomProvider<ApplicationCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        public ApplicationCustomProvider(): base("Application", CustomItemRange.Self)
        {
        }
    }
}
