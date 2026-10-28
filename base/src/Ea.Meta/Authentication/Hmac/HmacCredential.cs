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
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authentication.Hmac;

/// <summary>
/// HMAC（Hash-based Message Authentication Code，基于哈希的消息认证码）身份证书
/// </summary>
[XmlSerializable]
[GuidAttribute("04299e03-802e-4dcf-97a0-7bdad53919bc")] //039e29042e80cf4d97a07bdad53919bc
public sealed class HmacCredential
{
    /// <summary>
    /// 
    /// </summary>
    const long TIMESTAMP_RANGE = 300000;

    /// <summary>
    /// 
    /// </summary>
    public Comb AccessKey
    {
        get;
        set;
    }

    /// <summary>
    /// 一次性随机码
    /// </summary>
    public string Nonce
    {
        get;
        set;
    }

    /// <summary>
    /// 时间戳
    /// </summary>
    public long Timestamp
    {
        get;
        set;
    }

    /// <summary>
    /// 签名
    /// </summary>
    public string Signature
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public IPAddress IpAddress
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected AuthenticatingResult Authenticate(IRunningContext runningContext)
    {
        // 检查时间戳（毫秒）
        if (Math.Abs(DateTimeUtil.GetUnixTimestamp(DateTime.UtcNow) - Timestamp) > TIMESTAMP_RANGE)
        {
            return AuthenticatingResult.CreateFailure("时间戳过期");
        }

        // 检查一次性随机码
        if (!runningContext.Service<IHmacNonceService>().CheckNonce(runningContext, AccessKey, Nonce))
        {
            return AuthenticatingResult.CreateFailure("重复发起请求");
        }

        HmacClient hmacClient = runningContext.Service<IHmacClientService>().Get(AccessKey);
        Identity identity = hmacClient.EnsureIdentity(runningContext, IpAddress);
        HmacVisitorClient client = ClientManager.GetInstance(runningContext.Kernel).Get<HmacVisitorClient>();
        return AuthenticatingResult.CreateSuccess(identity.LoginableId, identity.LoginName, identity.UserKey, client.Key);
    }
}
