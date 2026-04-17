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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 用户角色
    /// </summary>
    public sealed class UserRoles
    {
        private readonly HashSet<DataKey> roleKeys;
        private readonly HashSet<string> roleNames;
        private readonly SystemRoles systemRoles;
        private readonly string rightKey;

        /// <summary>
        /// 用户角色空值
        /// </summary>
        public static readonly UserRoles Empty = new UserRoles();

        /// <summary>
        /// 
        /// </summary>
        private UserRoles()
        {
            roleKeys = new HashSet<DataKey>();
            roleNames = new HashSet<string>();
            systemRoles = SystemRoles.None;
            rightKey = String.Empty;
        }

        /// <summary>
        /// 用户角色
        /// </summary>
        /// <param name="roleKeys"></param>
        /// <param name="roleNames">角色名集合</param>
        /// <param name="systemRoles"></param>
        public UserRoles(ICollection<DataKey> roleKeys, ICollection<string> roleNames, SystemRoles systemRoles)
        {
            this.roleKeys = new HashSet<DataKey>(roleKeys);
            this.roleNames = new HashSet<string>(roleNames);
            this.systemRoles = systemRoles;

            if ((systemRoles & SystemRoles.SuperAdministrators) > 0)
            {
                rightKey = SystemRoles.SuperAdministrators.ToString();
            }
            else if ((systemRoles & SystemRoles.Administrators) > 0)
            {
                rightKey = SystemRoles.Administrators.ToString();
            }
            else
            {
                List<string> roleKeyStrings = new List<string>();
                foreach (DataKey roleKey in roleKeys)
                {
                    this.roleKeys.Add(roleKey);
                    roleKeyStrings.Add(roleKey.ToString());
                }
                roleKeyStrings.Sort();
                rightKey = CUtil.Join(roleKeyStrings, Formatter.COMMA);
            }
        }

        /// <summary>
        /// 静态系统角色
        /// </summary>
        public SystemRoles SystemRoles
        {
            get { return systemRoles; }
        }

        /// <summary>
        /// 
        /// </summary>
        public HashSet<string> RoleNames
        {
            get => roleNames;
        }

        /// <summary>
        /// 静态角色数据键集合
        /// </summary>
        public HashSet<DataKey> RoleKeys
        {
            get { return roleKeys; }
        }

        /// <summary>
        /// 从权限角度提取的键值，主要用于权限缓存
        /// </summary>
        public string RightKey
        {
            get { return rightKey; }
        }
    }
}
