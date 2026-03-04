using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface IActuatorFactory
    {
        /// <summary>
        /// 
        /// </summary>
        Type Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="subkey"></param>
        /// <param name="enableTransaction"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        object Create(IRunningContext runningContext, object subkey, bool enableTransaction, out ITransaction transaction);
    }
}
