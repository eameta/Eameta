using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DaoActuatorFactory: AbstractActuatorFactory<IDao>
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
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            IDao dao = entityConfigurator.DaoFactory.OpenDao(runningContext, new GeneralInterceptor());
            transaction = enableTransaction ? dao.BeginTransaction() : null;
            return dao;
        }
    }
}
