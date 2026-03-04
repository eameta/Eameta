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
    /// 用户角色关系来源表新增时，释放用户对应的角色用户关系
    /// </summary>
    sealed class UserRoleUserAddTrigger : AbstractUserRoleUserAlterTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userRoleBentitySpec"></param>
        /// <param name="userRoleTransference"></param>
        internal UserRoleUserAddTrigger(UserRoleBentitySpec userRoleBentitySpec, UserRoleTransference userRoleTransference)
            : base(Plain.DeserializeComb("0391a71b3d06fc428bcf4ceb85cdd586"), userRoleBentitySpec, userRoleTransference, DataStatus.New, DataTriggerStage.After)
        {
        }
    }
}
