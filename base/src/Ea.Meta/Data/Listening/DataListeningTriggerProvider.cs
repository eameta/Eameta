using System;
using System.Collections.Generic;
using System.Text;
using Ea.Collections;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Triggering;

namespace Ea.Data.Listening
{
    /// <summary>
    /// 数据侦听器的触发器提供器
    /// </summary>
    sealed class DataListeningTriggerProvider: AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            AddOnlyCollection<IDataTrigger> triggers = new AddOnlyCollection<IDataTrigger>();
            foreach(DataListening dataListening in runningContext.Service<IDataListeningService>().Listenings)
            {
                AddTriggers(triggers, dataListening);
            }
            return triggers;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="triggers"></param>
        /// <param name="dataListening"></param>
        private static void AddTriggers(ICollection<IDataTrigger> triggers, DataListening dataListening)
        {
            Comb templateId = dataListening.Id;

            if (dataListening.IsSupportNew)
            {
                Comb id = templateId.Xor(DataStatus.New);
                triggers.Add(new DataListeningTrigger(id, dataListening, DataStatus.New));
            }

            if (dataListening.IsSupportDeleting)
            {
                Comb id = templateId.Xor(DataStatus.Deleting);
                triggers.Add(new DataListeningTrigger(id, dataListening, DataStatus.Deleting));
            }

            if (dataListening.IsSupportExisting)
            {
                Comb existingTemplateId = templateId.Xor(DataStatus.Existing);
                foreach(JoinEntityFieldBits joinEntityFieldBits in dataListening.ListenedSourceFieldBits)
                {
                    Comb id = existingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
                    triggers.Add(new DataListeningTrigger(id, dataListening, joinEntityFieldBits));
                }
            }
        }
    }
}
