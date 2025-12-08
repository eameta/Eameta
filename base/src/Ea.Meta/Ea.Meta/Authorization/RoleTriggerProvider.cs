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
    sealed class RoleTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            // 自身对应自身的关系
            foreach(string entityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(RoleEntityTag.NAME))
            {
                Entity entity = runningContext.Service<IEntityService>().Get(entityName);
                triggers.Add(new RoleAddingTrigger(entity));
            }

            RoleInheritBentitySpec bentitySpec = BentitySpec.Get<RoleInheritBentitySpec>(runningContext);
            foreach (RoleInheritItem roleInheritItem in bentitySpec.Items)
            {
                triggers.Add(new RoleInheritItemAddingTrigger(bentitySpec, roleInheritItem));
                triggers.Add(new RoleInheritItemModifyingTrigger(bentitySpec, roleInheritItem));
                triggers.Add(new RoleInheritItemDeletingTrigger(bentitySpec, roleInheritItem));
            }

            return triggers;
        }
    }
}
