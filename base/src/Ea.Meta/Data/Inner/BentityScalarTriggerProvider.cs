using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityScalarTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            foreach (BentityScalar bentityScalar in runningContext.Service<IBentityScalarService>().GetModels(runningContext))
            {
                triggers.Add(new BentityScalarTrigger(bentityScalar, DataStatus.New, DataTriggerStage.After));
                triggers.Add(new BentityScalarTrigger(bentityScalar, DataStatus.Existing, DataTriggerStage.After));
                triggers.Add(new BentityScalarTrigger(bentityScalar, DataStatus.Deleting, DataTriggerStage.After));
            }

            return triggers;
        }
    }
}
