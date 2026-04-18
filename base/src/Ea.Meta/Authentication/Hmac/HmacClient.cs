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
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Hmac;

/// <summary>
/// 
/// </summary>
public sealed class HmacClient
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="bentitySpec"></param>
    /// <param name="data"></param>
    internal HmacClient(HmacClientBentitySpec bentitySpec, Edata data)
    {
        AccessKey = data.GetComb(bentitySpec.AccessKeyBfield.EntityFieldName);
        SecretKey = data.GetString(bentitySpec.SecretKeyBfield.EntityFieldName);
        SignType = data.GetEnum<HashType>(bentitySpec.SignTypeBfield.EntityFieldName);
        LoginableId = data.GetComb(bentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName);
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb AccessKey
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string SecretKey
    {
        get;
        set;
    }

    /// <summary>
    /// 签名类型
    /// </summary>
    public HashType SignType
    {
        get;
        set;
    }

    /// <summary>
    /// 登录账号
    /// </summary>
    public Comb LoginableId
    {
        get;
        set;
    }

    /// <summary>
    /// 会话Id
    /// </summary>
    public Comb IdentityId
    {
        get;
        internal set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="ipAddress"></param>
    /// <returns></returns>
    public Identity EnsureIdentity(IRunningContext runningContext, IPAddress ipAddress)
    {
        IIdentityService service = runningContext.Service<IIdentityService>();
        Identity identity;

        if (!IdentityId.IsEmpty)
        {
            if (service.TryGet(runningContext, IdentityId, out identity))
            {
                // 返回已有会话
                return identity;
            }

            // 清空会话重新创建
            IdentityId = Comb.Empty;
        }

        IClient client = new HmacVisitorClient(ipAddress, false);
        identity = service.EnsureByLoginable(runningContext, client, LoginableId);
        IdentityId = identity.Id;
        return identity;
    }
}
