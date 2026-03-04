using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class UserRoleTriggerProvider : AbstractDataTriggerProvider
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            UserRoleBentitySpec bentitySpec;
            if (!BentitySpec.TryGetValid<UserRoleBentitySpec>(runningContext, out bentitySpec))
            {
                return triggers;
            }

            try
            {
                foreach (UserRoleTransference transference in bentitySpec.Transferences)
                {
                    triggers.Add(new UserRoleUserAddTrigger(bentitySpec, transference));
                    triggers.Add(new UserRoleUserModifyTrigger(bentitySpec, transference));
                    triggers.Add(new UserRoleUserDeleteTrigger(bentitySpec, transference));
                }
            }
            catch(Exception ex)
            {
                Logger.Error("Fail to create trigger.", ex);
            }

            return triggers;
        }
    }
}
