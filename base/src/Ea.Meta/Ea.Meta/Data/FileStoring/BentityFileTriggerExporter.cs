using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Triggering;

namespace Ea.Data.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityFileTriggerExporter: AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            BentityFileBentitySpec specification;
            if (BentitySpec.TryGetValid<BentityFileBentitySpec>(runningContext, out specification))
            {
                triggers.Add(new BentityFileAddingTrigger(specification));
                triggers.Add(new BentityFileModifyingTrigger(specification));
            }

            return triggers;
        }
    }
}
