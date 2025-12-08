using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BfieldChildAggregationInnercomputingProvider : AbstractInnercomputingProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings)
        {
            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                foreach (Bfield bfield in bentity.Fields)
                {
                    AbstractFieldBfield fieldBfield = bfield as AbstractFieldBfield;
                    if (fieldBfield == null || fieldBfield.ChildAggregation == null || fieldBfield.ChildAggregation.IsEmpty)
                    {
                        continue;
                    }

                    JoinFieldBits joinFieldBits = fieldBfield.ChildAggregation.GetDependentFields(runningContext);
                    foreach (JoinEntityFieldBits joinEntityFieldBits in joinFieldBits)
                    {
                        intercomputings.Add(new BfieldChildAggregationInnercomputing(fieldBfield.ChildAggregation, joinEntityFieldBits));
                    }
                }
            }
        }
    }
}
