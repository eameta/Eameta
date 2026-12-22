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

namespace Ea.Authorization
{
    /// <summary>
    /// 提交后释放角色权限缓存；避免“清完又被并发请求写回旧值”。
    /// </summary>
    internal sealed class ReleaseRoleRightCacheCommand : AbstractCommand
    {
        private readonly DataKey roleKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleKey"></param>
        public ReleaseRoleRightCacheCommand(DataKey roleKey)
        {
            this.roleKey = roleKey;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            if (!roleKey.IsEmpty)
            {
                Service<IRightService>().RefreshRoleRight(roleKey);
            }
        }
    }
}
