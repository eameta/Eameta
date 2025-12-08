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
    public abstract class BentityOperationAct<T>: Act where T: BentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="dataId"></param>
        protected BentityOperationAct(T operation, Comb dataId)
        {
            Operation = operation;
            DataId = dataId;
        }

        /// <summary>
        /// 
        /// </summary>
        protected T Operation
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected Comb DataId
        {
            get;
            private set;
        }
    }
}
