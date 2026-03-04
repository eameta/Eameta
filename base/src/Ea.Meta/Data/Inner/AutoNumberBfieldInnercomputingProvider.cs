using Ea.Data.AutoNumerical;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class AutoNumberBfieldInnercomputingProvider : AbstractInnercomputingProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intercomputings"></param>
        protected override void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings)
        {
            foreach(AutoNumber autoNumber in runningContext.Service<IAutoNumberService>().GetModels(runningContext))
            {
                intercomputings.Add(new AutoNumberBfieldInnercomputing(autoNumber));
            }
        }
    }
}
