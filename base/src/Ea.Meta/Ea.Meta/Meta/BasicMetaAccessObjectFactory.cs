using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BasicMetaAccessObjectFactory : AbstractActuatorFactory<BasicMetaAccessObject>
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
            BasicMetaAccessObject bmao = new BasicMetaAccessObject(runningContext, DataConfigurationSection.GetCurrent());
            transaction = enableTransaction ? bmao.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted) : null;
            return bmao;
        }
    }
}
