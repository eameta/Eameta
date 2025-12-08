using Ea.Scheduling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    sealed class PollingJobPane: AbstractJobPane
    {
        /// <summary>
        /// 
        /// </summary>
        public PollingJobPane(): base(nameof(UsualJobGroup.Polling))
        {
        }
    }
}
