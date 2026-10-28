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
using System.Runtime.InteropServices;
using Ea.Api;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Json;
using Ea.Web.Configuration;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("e5d67403-9d5e-4ded-90c7-a4fa7e443e9c")] //0374d6e55e9ded4d90c7a4fa7e443e9c
    public sealed class Logout : AbstractApiHandler<ApiStringReturn, string>
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string Process()
        {
            Comb identityId = Principal.Current.Identity.Id;
            if (identityId == Comb.Empty)
            {
                // 无会话标识，不需要注销会话（比如未登录）
                return identityId.ToString();
            }

            try
            {
                RunningContext.Transact($"手动注销会话：{identityId}。", trc =>
                    {
                        // 
                        trc.Service<IIdentityService>().Delete(trc, identityId, LogoutReason.Logout, null);
                    });
            }
            finally
            {
                // 删除Cookie
                WebConfiguration.GetCurrent(Kernel).Authentication.DeleteIdentityCookie(HttpContext);
            }
            return identityId.ToString();
        }
    }
}