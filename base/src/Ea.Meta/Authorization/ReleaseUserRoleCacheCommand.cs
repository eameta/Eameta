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
using System.Linq;
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 提交后释放用户角色缓存；在事务内登记，避免“清完又被并发请求写回旧值”。
    /// </summary>
    internal sealed class ReleaseUserRoleCacheCommand : AbstractCommand
    {
        private readonly DataKey[] userKeys;
        private readonly bool all;

        /// <summary>
        /// 释放全部用户角色缓存
        /// </summary>
        public ReleaseUserRoleCacheCommand()
        {
            all = true;
            userKeys = Array.Empty<DataKey>();
        }

        /// <summary>
        /// 释放指定用户的用户角色缓存
        /// </summary>
        /// <param name="userKeys"></param>
        public ReleaseUserRoleCacheCommand(IEnumerable<DataKey> userKeys)
        {
            this.userKeys = userKeys?
                .Where(item => !item.IsEmpty)
                .Distinct()
                .ToArray() ?? Array.Empty<DataKey>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            IUserRoleService service = Service<IUserRoleService>();
            if (all)
            {
                service.ReleaseCache();
                return;
            }

            foreach (DataKey userKey in userKeys)
            {
                service.ReleaseCache(userKey);
            }
        }
    }
}
