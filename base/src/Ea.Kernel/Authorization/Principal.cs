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

using Ea.Authentication;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Principal : ClaimsPrincipal
    {
        private readonly Identity identity;
        private readonly UserRoles userRoles;
        private readonly SystemRoles additionalRoles;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identity"></param>
        /// <param name="userRoles"></param>
        /// <param name="additionalRoles"></param>
        public Principal(Identity identity, UserRoles userRoles, SystemRoles additionalRoles)
        {
            ArgumentValidation.CheckNull(nameof(identity), identity);
            ArgumentValidation.CheckNull(nameof(userRoles), userRoles);

            this.identity = identity;
            this.userRoles = userRoles;
            this.additionalRoles = additionalRoles;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identity"></param>
        /// <param name="additionalRoles"></param>
        public Principal(Identity identity, SystemRoles additionalRoles)
        {
            ArgumentValidation.CheckNull(nameof(identity), identity);

            this.identity = identity;
            userRoles = UserRoles.Empty;
            this.additionalRoles = additionalRoles;
        }

        /// <summary>
        /// 
        /// </summary>
        public override Identity Identity
        {
            get { return identity; }
        }

        /// <summary>
        /// 补充角色
        /// </summary>
        public SystemRoles AdditionalRoles
        {
            get { return additionalRoles; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public bool IsInRole(SystemRoles role)
        {
            return role == 0 || (userRoles.SystemRoles & role) > 0 || (AdditionalRoles & role) > 0;
        }

        /// <summary>
        /// 用户角色
        /// </summary>
        public UserRoles UserRoles
        {
            get { return userRoles; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public override bool IsInRole(string role)
        {
            ArgumentValidation.CheckEmpty(nameof(role), role);
            char firstChr = role[0];
            if (char.IsDigit(firstChr))
            {
                return UserRoles.RoleKeys.Contains(Plain.DeserializeDataKey(role));
            }
            else
            {
                if (systemRoleNames.Contains(role))
                {
                    SystemRoles systemRoles = Plain.DeserializeEnum<SystemRoles>(role);
                    return (UserRoles.SystemRoles & systemRoles) > 0 || (AdditionalRoles & systemRoles) > 0;
                }
                else
                {
                    return UserRoles.RoleNames.Contains(role);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            return String.Format("{0}, AdditionalRoles={1}", Identity.Inspect(), AdditionalRoles);
        }

        private readonly static HashSet<string> systemRoleNames;

        /// <summary>
        /// 
        /// </summary>
        static Principal()
        {
            systemRoleNames = new HashSet<string>();
            foreach(SystemRoles item in EnumUtil.GetSingles<SystemRoles>())
            {
                systemRoleNames.Add(item.ToString());
            }
        }

        #region 当前线程存储的用户信息

        private static readonly AsyncLocal<Principal> _current = new AsyncLocal<Principal>();
        private static readonly Principal Nobody = new Principal(new Identity(), SystemRoles.None);

        /// <summary>
        /// 获取当前用户
        /// </summary>
        public static new Principal Current
        {
            get
            {
                var principal = _current.Value;
                if (principal == null)
                {
                    return Nobody;
                }
                return principal;
            }
        }

        /// <summary>
        /// 设置当前用户
        /// </summary>
        /// <param name="principal"></param>
        public static void SetCurrent(Principal principal)
        {
            ArgumentValidation.CheckNull(nameof(principal), principal);

            var existed = _current.Value;

            if (existed != null && existed.Identity.IsAuthenticated)
            {
                // 已认证用户不允许被覆盖（除非是同一用户）
                if (existed.Identity.UserKey != principal.Identity.UserKey)
                {
                    throw new EaException("Cannot reassignment Principal.");
                }
            }

            _current.Value = principal;
        }

        /// <summary>
        /// 清除当前用户（用于请求结束清理）
        /// </summary>
        public static void Clear()
        {
            _current.Value = null;
        }

        #endregion
    }
}