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
using System.Collections.Concurrent;
using System.Collections.Generic;
using Ea.Concurrent;
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof (IRightService), typeof (IModuleService), typeof(IBentitySpecService), typeof(IPurviewPointService))]
    internal sealed class RightService : AbstractService, IRightService
    {
        private RightLayout layout;
        private ConcurrentDictionary<DataKey, RoleRight> roleRightCache;
        private ConcurrentDictionary<string, RoleRights> userRoleRightsCache;

        /// <summary>
        /// 权限布局
        /// </summary>
        public RightLayout Layout
        {
            get { return layout; }
        }

        /// <summary>
        /// 获取角色权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleKey"></param>
        /// <returns></returns>
        public RoleRight GetRoleRight(IRunningContext runningContext, DataKey roleKey)
        {
            return XmlUtil.Clone(runningContext.Kernel, GetRoleRightImpl(runningContext, roleKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleKey"></param>
        /// <returns></returns>
        private RoleRight GetRoleRightImpl(IRunningContext runningContext, DataKey roleKey)
        {
            return roleRightCache.GetOrAdd(roleKey, delegate { return LoadRoleRight(runningContext, roleKey); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleKey"></param>
        /// <returns></returns>
        private static RoleRight LoadRoleRight(IRunningContext runningContext, DataKey roleKey)
        {
            RoleRightBentitySpec specification = runningContext.Service<IBentitySpecService>().GetValid<RoleRightBentitySpec>();

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(specification.EntityName, true)
                .Add(specification.RoleBfield.EntityBicite.BuildEq(roleKey));

            Edata roleData = criteria.UniqueResult();
            if (roleData == null)
            {
                return new RoleRight(roleKey);
            }

            string xml = roleData.GetString(specification.ContentBfield.EntityFieldName);
            return XmlUtil.Deserialize<RoleRight>(runningContext.Kernel, xml);
        }

        /// <summary>
        /// 释放角色权限缓存（同时释放所有包含该角色的用户权限缓存）
        /// </summary>
        /// <param name="roleKey"></param>
        public void RefreshRoleRight(DataKey roleKey)
        {
            RoleRight roleRight;
            roleRightCache.TryRemove(roleKey, out roleRight);
            // 释放对应用户权限
            foreach(KeyValuePair<string, RoleRights> userRightPair in userRoleRightsCache)
            {
                RoleRights userRights;
                if (userRightPair.Value.ContainsRole(roleKey))
                {
                    userRoleRightsCache.TryRemove(userRightPair.Key, out userRights);
                }
            }
        }

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public UserRight GetUserRight(IRunningContext runningContext, Principal principal)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(principal), principal);
            return new UserRight(principal.Identity.UserKey, principal.AdditionalRoles, GetUserRoleRightsImpl(runningContext, principal.UserRoles));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userRoles"></param>
        /// <returns></returns>
        public RoleRights GetUserRoleRights(IRunningContext runningContext, UserRoles userRoles)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(userRoles), userRoles);
            return GetUserRoleRightsImpl(runningContext, userRoles);
        }

        /// <summary>
        /// 获取用户角色权限合并
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userRoles"></param>
        /// <returns></returns>
        private RoleRights GetUserRoleRightsImpl(IRunningContext runningContext, UserRoles userRoles)
        {
            return userRoleRightsCache.GetOrAdd(userRoles.RightKey, delegate { return LoadRoleRights(runningContext, userRoles); });
        }

        /// <summary>
        /// 载入角色合并权限（获取用户的所有角色权限，合并计算）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userRoles"></param>
        /// <returns></returns>
        private RoleRights LoadRoleRights(IRunningContext runningContext, UserRoles userRoles)
        {
            List<RoleRight> roleRights = new List<RoleRight>(userRoles.RoleKeys.Count);
            foreach (DataKey roleKey in userRoles.RoleKeys)
            {
                RoleRight roleRight = GetRoleRightImpl(runningContext, roleKey);
                roleRights.Add(roleRight);
            }
            return new RoleRights(runningContext, Layout, userRoles.SystemRoles, roleRights);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            layout = new RightLayout(runningContext);
            roleRightCache = new ConcurrentDictionary<DataKey, RoleRight>();
            userRoleRightsCache = new ConcurrentDictionary<string, RoleRights>();
        }
    }
}