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
    public sealed class AddOperationAct: BentityOperationAct<AddOperation>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="dataId"></param>
        public AddOperationAct(AddOperation operation, Comb dataId): base(operation, dataId)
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
