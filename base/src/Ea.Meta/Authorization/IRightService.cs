// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
