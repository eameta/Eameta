using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Triggering;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DependantBreakTrigger : AbstractDataTrigger
    {
        private static readonly Comb TemplateId = Plain.DeserializeComb("0374d66191f75f40bd2700b3f70ce6df");

        private readonly BentityDependant dependant;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dependant"></param>
        public DependantBreakTrigger(BentityDependant dependant)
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
                requirement.BreakAll(runningContext, data);
            }
        }
    }
}
