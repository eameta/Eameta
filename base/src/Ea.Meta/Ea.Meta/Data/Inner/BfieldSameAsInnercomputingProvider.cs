using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BfieldSameAsInnercomputingProvider : AbstractInnercomputingProvider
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
                if (!bentity.IsChild)
                {
                    continue;
                }

                foreach (Bfield bfield in bentity.Fields)
                {
                    AbstractNativeBfield nativeBfield = bfield as AbstractNativeBfield;
                    if (nativeBfield == null || !nativeBfield.HasSameAsParentBfield(runningContext))
                    {
                        continue;
                    }

                    intercomputings.Add(new BfieldSameAsFromInnercomputing(runningContext, nativeBfield));
                    intercomputings.Add(new BfieldSameAsInnercomputing(runningContext, nativeBfield));
                }
            }
        }
    }
}
