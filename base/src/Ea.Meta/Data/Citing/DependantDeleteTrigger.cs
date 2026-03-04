using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Triggering;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DependantDeleteTrigger : AbstractDataTrigger
    {
        private static readonly Comb TemplateId = Plain.DeserializeComb("0374d662d261834c98be62e6064fd930");

        private readonly BentityDependant dependant;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dependant"></param>
        public DependantDeleteTrigger(BentityDependant dependant)
            : base(dependant.Bentity.Id.Xor(TemplateId), dependant.EntityName, DataStatus.Deleting, null, DataTriggerStage.Before)
        {
            this.dependant = dependant;
        }

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            foreach (BentityRequirement requirement in dependant.Requirements)
            {
                requirement.DeleteAll(runningContext, data);
            }
        }
    }
}
