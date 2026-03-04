using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DataSchemaPreparation : IDataSchemaPreparation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            EntityConfigurator configurator = runningContext.Service<IEntityService>().Configurator;
            configurator.SynchronizeSchema(runningContext, null, false);
        }
    }
}
