using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Triggering;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承项对应的表数据修改，重算相关的角色继承数据
    /// </summary>
    sealed class RoleInheritItemModifyingTrigger : AbstractRoleInheritItemTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleInheritBentitySpec"></param>
        /// <param name="roleInheritItem"></param>
        internal RoleInheritItemModifyingTrigger(RoleInheritBentitySpec roleInheritBentitySpec, RoleInheritItem roleInheritItem)
            : base(Plain.DeserializeComb("037a27f68c400d46a3e0d6f3457e7e41"), roleInheritBentitySpec, roleInheritItem, DataStatus.Existing, DataTriggerStage.After)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            new RoleInheritCalculator().Calculate(runningContext);
            new UserRoleCalculator().ReleaseAll(runningContext);
        }
    }
}
