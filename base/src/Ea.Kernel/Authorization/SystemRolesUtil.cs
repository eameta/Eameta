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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public static class SystemRolesUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public static void Check(string name)
        {
            foreach (SystemRoles systemRole in EnumUtil.Split(SystemRoles.All))
            {
                if (string.Equals(name, systemRole.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException($"名称{name}与系统角色名冲突，请调整！");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="systemRoleName"></param>
        /// <param name="systemRole"></param>
        /// <returns></returns>
        public static bool TryGet(string systemRoleName, out SystemRoles systemRole)
        {
            foreach (SystemRoles sr in EnumUtil.Split(SystemRoles.All))
            {
                if (string.Equals(systemRoleName, sr.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    systemRole = sr;
                    return true;
                }
            }

            systemRole = SystemRoles.None;
            return false;
        }
    }
}
