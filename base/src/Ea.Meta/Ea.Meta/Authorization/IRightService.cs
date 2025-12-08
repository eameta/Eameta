using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IRightService
    {
        /// <summary>
        /// 权限布局
        /// </summary>
        RightLayout Layout { get; }

        /// <summary>
        /// 获取角色权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleKey"></param>
        /// <returns></returns>
        RoleRight GetRoleRight(IRunningContext runningContext, DataKey roleKey);

        /// <summary>
        /// 刷新角色权限
        /// </summary>
        /// <param name="roleKey"></param>
        void RefreshRoleRight(DataKey roleKey);

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <returns></returns>
        UserRight GetUserRight(IRunningContext runningContext, Principal principal);

        /// <summary>
        /// 获取用户角色组权限组
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userRoles"></param>
        /// <returns></returns>
        RoleRights GetUserRoleRights(IRunningContext runningContext, UserRoles userRoles);
    }
}
