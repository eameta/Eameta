using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DependentTargetBuilder : BentityComputingTargetBuilder<DependentTarget, DependentComputing>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        protected override DependentTarget CreateTarget(string targetEntityName)
        {
            return new DependentTarget(targetEntityName);
        }
    }
}
