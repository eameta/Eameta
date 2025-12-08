using Ea.Data.Expressive;
using Ea.Data.Interactive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class InterInnercomputingProvider : AbstractInnercomputingProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intercomputings"></param>
        protected override void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings)
        {
            foreach(BfieldIntercomputation bfieldIntercomputation in runningContext.Service<IBfieldIntercomputationService>().All)
            {
                foreach(JoinEntityFieldBits joinEntityFieldBits in bfieldIntercomputation.DependentFields)
                {
                    intercomputings.Add(new InterInnercomputing(bfieldIntercomputation, joinEntityFieldBits));
                }
            }

            foreach(BentityIntercomputation bentityIntercomputation in runningContext.Service<IBentityIntercomputationService>().Intercomputations)
            {
                foreach (JoinEntityFieldBits joinEntityFieldBits in bentityIntercomputation.DependentFields)
                {
                    intercomputings.Add(new InterInnercomputing(bentityIntercomputation, joinEntityFieldBits));
                }
            }
        }
    }
}
