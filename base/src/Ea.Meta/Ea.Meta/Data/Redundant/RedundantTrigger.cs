using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Command;
using Ea.Data.Triggering;

namespace Ea.Data.Redundant
{
    /// <summary>
    /// 
    /// </summary>
    sealed class RedundantTrigger : AbstractDataTrigger
    {
        private static readonly Comb TemplateId = Plain.DeserializeComb("037cf24f89e00f4c9c9bbc21628a9f90");

        private readonly RedundantSubscribing subscribing;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subscribing"></param>
        public RedundantTrigger(RedundantSubscribing subscribing)
            : base(subscribing.SiciteBfield.Id.Xor(TemplateId), subscribing.SiciteBfield.TargetBentity.EntityName, DataStatus.Existing, subscribing.DependentFields.Bits, DataTriggerStage.After)
        {
            this.subscribing = subscribing;
        }

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            List<Edata> redundantTargetDatas = runningContext.Actuator<IDao>()
                .CreateCriteria(subscribing.SiciteBfield.Parent.EntityName)
                .Add(subscribing.SiciteBfield.EntitySicite.BuildEq(null, null, data.Id))
                .List();
            
            foreach(Edata redundantTargetData in redundantTargetDatas)
            {
                subscribing.AssignTo(data, redundantTargetData);
                if (redundantTargetData.IsUpdated())
                {
                    EdataModifyCommand.Execute(runningContext, redundantTargetData);
                }
            }
        }
    }
}
