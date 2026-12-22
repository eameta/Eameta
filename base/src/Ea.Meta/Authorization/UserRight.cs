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
using System.Collections;
using System.Collections.Generic;
using Ea.Authorization.Data;
using Ea.Authorization.Field;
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
        /// 检查字段权限（独立授权）
        /// </summary>
        /// <param name="entityName">表名</param>
        /// <param name="fieldName">字段名</param>
        /// <returns></returns>
        public BfieldPurviewTypes CheckBfield(string entityName, string fieldName)
        {
            if (string.IsNullOrEmpty(entityName) || string.IsNullOrEmpty(fieldName))
            {
                return BfieldPurviewTypes.None;
            }

            if (isAllRights)
            {
                return BfieldPurviewTypes.All;
            }

            return ((IRight)roleRights).Check(entityName, fieldName);
        }

        /// <summary>
        /// 检查字段权限（独立授权）
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public BfieldPurviewTypes CheckBfield(Bfield bfield)
        {
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            return CheckBfield(bfield.Parent.EntityName, bfield.Name);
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
