using Ea.Acting;
using Ea.Data.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ModifyOperationAct : BentityOperationAct<ModifyOperation>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="dataId"></param>
        public ModifyOperationAct(ModifyOperation operation, Comb dataId): base(operation, dataId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Execute(IRunningContext runningContext)
        {
            Operation.Execute(runningContext, DataId);
        }
    }
}
