using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 依存目标模型
    /// </summary>
    public sealed class DependentTarget : BentityComputingTarget<DependentComputing>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        public DependentTarget(string targetEntityName)
            : base(targetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computingId"></param>
        /// <param name="source"></param>
        public void Recompute(IRunningContext runningContext, Comb computingId, Edata source)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("data", source);

            // 清空重算涉及到的所有字段
            DependentComputing computing = GetComputing(computingId);
            DependentComputingTrigger.EnsureExistingOrDeleting(runningContext, computing, source);
        }
    }
}
