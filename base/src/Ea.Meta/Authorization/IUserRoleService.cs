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
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserRoleService: IService
    {
        /// <summary>
        /// 获取用户的所有角色
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        UserRoles GetRoles(IRunningContext runningContext, DataKey userKey);

        /// <summary>
        /// 释放所有缓存
        /// </summary>
        void ReleaseCache();

        /// <summary>
        /// 释放指定用户的缓存
        /// </summary>
        /// <param name="userKey"></param>
        void ReleaseCache(DataKey userKey);
    }
}
