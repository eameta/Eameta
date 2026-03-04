using System;
using System.Collections;
using System.Collections.Generic;
using Ea.Authorization.Data;
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 用户权限
    /// </summary>
    public sealed class UserRight
    {
        private readonly DataKey userKey;
        private readonly bool isAllRights;
        private readonly SystemRoles additionalRoles;
        private readonly RoleRights roleRights;

        /// <summary>
        /// 用户权限
        /// </summary>
        /// <param name="userKey"></param>
        /// <param name="additionalRoles"></param>
        /// <param name="roleRights"></param>
        internal UserRight(DataKey userKey, SystemRoles additionalRoles, RoleRights roleRights)
        {
            this.userKey = userKey;
            this.additionalRoles = additionalRoles;
            // 系统管理组 和 超级系统管理组 拥有所有权限
            isAllRights = (additionalRoles & (SystemRoles.Administrators | SystemRoles.SuperAdministrators)) > 0;
            this.roleRights = roleRights;
        }

        /// <summary>
        /// 用户数据键
        /// </summary>
        public DataKey UserKey
        {
            get { return userKey; }
        }

        /// <summary>
        /// 附加角色
        /// </summary>
        public SystemRoles AdditionalRoles
        {
            get { return additionalRoles; }
        }

        /// <summary>
        /// 是否拥有全部权限
        /// </summary>
        public bool IsAllRights
        {
            get { return isAllRights || roleRights.IsAllRights; }
        }

        /// <summary>
        /// 检查权限
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public bool Check(Comb itemId)
        {
            return isAllRights || roleRights.Check(itemId);
        }

        /// <summary>
        /// 
        /// </summary>
        public RoleRights RoleRights
        {
            get { return roleRights; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <returns></returns>
        public static UserRight Get(IRunningContext runningContext, Principal principal)
        {
            return runningContext.Service<IRightService>().GetUserRight(runningContext, principal);
        }
    }
}
