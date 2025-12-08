using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ConfigurationAccessObjectFactory : AbstractActuatorFactory<CustomAccessObject>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="subkey"></param>
        /// <param name="enableTransaction"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        protected override object Create(IRunningContext runningContext, object subkey, bool enableTransaction, out ITransaction transaction)
        {
            CustomAccessObject cao = new CustomAccessObject(runningContext, DataConfigurationSection.GetCurrent());
            transaction = enableTransaction ? cao.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted) : null;
            return cao;
        }
    }
}
