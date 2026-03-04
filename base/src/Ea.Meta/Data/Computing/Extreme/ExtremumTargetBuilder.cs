using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExtremumTargetBuilder : BentityComputingTargetBuilder<ExtremumTarget, ExtremumComputing>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        protected override ExtremumTarget CreateTarget(string targetEntityName)
        {
            return new ExtremumTarget(targetEntityName);
        }
    }
}
