using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractInnercomputingProvider : IInnercomputingProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<IInnercomputing> IInnercomputingProvider.GetAll(IRunningContext runningContext)
        {
            List<IInnercomputing> intercomputings = new List<IInnercomputing>();
            AddAll(runningContext, intercomputings);
            return intercomputings;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intercomputings"></param>
        protected abstract void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings);
    }
}
