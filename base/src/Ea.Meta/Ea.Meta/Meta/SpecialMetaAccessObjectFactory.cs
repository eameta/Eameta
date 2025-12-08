using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SpecialMetaAccessObjectFactory : AbstractActuatorFactory<SpecialMetaAccessObject>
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
            SpecialMetaAccessObject smao = new SpecialMetaAccessObject(runningContext, DataConfigurationSection.GetCurrent());
            transaction = enableTransaction ? smao.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted) : null;
            return smao;
        }
    }
}
