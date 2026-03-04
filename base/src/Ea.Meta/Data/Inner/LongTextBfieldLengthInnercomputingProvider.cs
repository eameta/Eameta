using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class LongTextBfieldLengthInnercomputingProvider : AbstractInnercomputingProvider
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
                if (bentity.Entity.IsView)
                {
                    continue;
                }

                foreach (Bfield bfield in bentity.Fields)
                {
                    if (bfield is AbstractLongTextBfield longTextBfield && longTextBfield.LengthBfield != null)
                    {
                        JoinFieldBits joinFieldBits = new JoinFieldBits(bentity.Entity);
                        joinFieldBits.EnsureRoot().Add(longTextBfield.EntityField);
                        intercomputings.Add(new LongTextBfieldLengthInnercomputing(longTextBfield, joinFieldBits.EnsureRoot()));
                    }
                }
            }
        }
    }
}
