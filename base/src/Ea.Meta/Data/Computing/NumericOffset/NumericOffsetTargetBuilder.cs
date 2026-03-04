using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    sealed class NumericOffsetTargetBuilder : BentityComputingTargetBuilder<NumericOffsetTarget, NumericOffsetComputing>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        protected override NumericOffsetTarget CreateTarget(string targetEntityName)
        {
            return new NumericOffsetTarget(targetEntityName);
        }
    }
}
