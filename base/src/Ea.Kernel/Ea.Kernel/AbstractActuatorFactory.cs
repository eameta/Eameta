using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractActuatorFactory<T> : IActuatorFactory
    {
        private readonly Type acturatorType = typeof (T);

        Type IActuatorFactory.Type
        {
            get { return acturatorType; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="subkey"></param>
        /// <param name="enableTransaction"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        object IActuatorFactory.Create(IRunningContext runningContext, object subkey, bool enableTransaction, out ITransaction transaction)
        {
            return Create(runningContext, subkey, enableTransaction, out transaction);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="subkey"></param>
        /// <param name="enableTransaction"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        protected abstract object Create(IRunningContext runningContext, object subkey, bool enableTransaction, out ITransaction transaction);
    }
}
