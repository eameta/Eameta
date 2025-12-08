using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    sealed class PasswordEncryptionTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                foreach(PasswordBfield passwordBfield in bentity.GetFields<PasswordBfield>())
                {
                    triggers.Add(new PasswordEncryptionAddingTrigger(passwordBfield));
                    triggers.Add(new PasswordEncryptionModifyingTrigger(passwordBfield));
                }
            }

            return triggers;
        }
    }
}
