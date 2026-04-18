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
using Ea.Authorization;
using Ea.Web.Authorization;
using Ea.Web.UI;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 响应者模版的系统角色限制分析
    /// </summary>
    sealed class ResponderMoldSystemRolesParser
    {
        private readonly SystemRoles roles;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public ResponderMoldSystemRolesParser(Type type)
        {
            roles = SystemRoles.None;

            Stack<Type> stack = GetStack(type);
            while (stack.Count > 0)
            {
                Type current = stack.Pop();

                // 增加角色
                foreach (SystemRoleAddAttribute attr in current.GetCustomAttributes(typeof(SystemRoleAddAttribute), false))
                {
                    roles = roles | attr.Roles;
                }

                // 去掉角色
                foreach(SystemRoleRemoveAttribute attr in current.GetCustomAttributes(typeof(SystemRoleRemoveAttribute), false))
                {
                    roles = roles & (SystemRoles.All ^ attr.Roles);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static Stack<Type> GetStack(Type type)
        {
            Stack<Type> stack = new Stack<Type>();
            Type current = type;
            do
            {
                stack.Push(current);
                current = current.BaseType;
            } while (current != null && (current != typeof (AbstractHttpHandler)) && (current != typeof (AbstractPageControl)));
            return stack;
        }

        /// <summary>
        /// 
        /// </summary>
        public SystemRoles Roles
        {
            get { return roles; }
        }
    }
}
