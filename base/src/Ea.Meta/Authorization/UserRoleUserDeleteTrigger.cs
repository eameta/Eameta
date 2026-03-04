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
    /// 用户角色关系来源表删除时，释放用户对应的角色用户关系
    /// </summary>
    sealed class UserRoleUserDeleteTrigger : AbstractUserRoleUserAlterTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRoleBentitySpec"></param>
        /// <param name="userRoleTransference"></param>
        internal UserRoleUserDeleteTrigger(UserRoleBentitySpec userRoleBentitySpec, UserRoleTransference userRoleTransference)
            : base(Plain.DeserializeComb("0391a71db92b644ebc3e7647366df7d2"), userRoleBentitySpec, userRoleTransference, DataStatus.Deleting, DataTriggerStage.After)
        {
        }
    }
}
