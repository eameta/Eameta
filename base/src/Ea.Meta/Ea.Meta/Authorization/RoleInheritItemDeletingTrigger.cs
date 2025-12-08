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
    /// 角色继承项对应的表数据删除，重算相关的角色继承数据
    /// </summary>
    sealed class RoleInheritItemDeletingTrigger : AbstractRoleInheritItemTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleInheritBentitySpec"></param>
        /// <param name="roleInheritItem"></param>
        internal RoleInheritItemDeletingTrigger(RoleInheritBentitySpec roleInheritBentitySpec, RoleInheritItem roleInheritItem)
            : base(Plain.DeserializeComb("037a27f08bd642429f76125da546d41b"), roleInheritBentitySpec, roleInheritItem, DataStatus.Deleting, DataTriggerStage.After)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            DataKey fromKey = RoleInheritItem.FromJoinSequence.GetDataKey(runningContext, data);
            DataKey toKey = RoleInheritItem.ToJoinSequence.GetDataKey(runningContext, data);
            Save(runningContext, fromKey, toKey);
            new UserRoleCalculator().ReleaseBy2Role(runningContext, fromKey, toKey);
        }
    }
}
