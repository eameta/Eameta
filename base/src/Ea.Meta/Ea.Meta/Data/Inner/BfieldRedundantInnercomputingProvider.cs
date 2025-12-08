using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BfieldRedundantInnercomputingProvider : AbstractInnercomputingProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intercomputings"></param>
        protected override void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings)
        {
            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                foreach (Bfield bfield in bentity.Fields)
                {
                    if (bfield is AbstractNativeBfield nativeBfield && nativeBfield.IsRedundant)
                    {
                        intercomputings.Add(new BfieldRedundantInnercomputing(nativeBfield));
                    }
                }
            }
        }
    }
}
