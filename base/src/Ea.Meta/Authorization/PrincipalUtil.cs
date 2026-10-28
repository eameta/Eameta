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
using Ea.Authentication.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization;

/// <summary>
/// 
/// </summary>
public static class PrincipalUtil
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="identity"></param>
    /// <returns></returns>
    public static Principal Create(IRunningContext runningContext, Identity identity)
    {
        UserRoles userRoles = runningContext.Service<IUserRoleService>().GetRoles(runningContext, identity.UserKey);
        return new Principal(identity, userRoles, GetAdditionalRoles(runningContext.Kernel, identity, identity.Ip, identity.IsLocal));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="client"></param>
    /// <param name="ip"></param>
    /// <param name="isLocal"></param>
    /// <returns></returns>
    public static Principal Create(IRunningContext runningContext, IClient client, IPAddress ip, bool isLocal)
    {
        Identity identity = new Identity();
        identity.Client = client;
        return new Principal(identity, GetAdditionalRoles(runningContext.Kernel, identity, ip, isLocal));
    }

    /// <summary>
    /// 获取系统角色
    /// </summary>
    /// <param name="kernel"></param>
    /// <param name="identity"></param>
    /// <param name="ip"></param>
    /// <param name="isLocal"></param>
    /// <returns></returns>
    private static SystemRoles GetAdditionalRoles(Kernel kernel, Identity identity, IPAddress ip, bool isLocal)
    {
        return AuthenticationConfiguration.GetCurrent(kernel).GetSystemRoles(kernel, identity, ip, isLocal);
    }
}
