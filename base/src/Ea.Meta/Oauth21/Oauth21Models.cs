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

namespace Ea.Oauth21;

/// <summary>
/// 一次性登录凭据（授权端点用）。
/// </summary>
public sealed class Oauth21CredentialRequest
{
    /// <summary>
    /// 登录名
    /// </summary>
    public string LoginName
    {
        get;
        set;
    }

    /// <summary>
    /// 密码（仅用于一次性的平台身份验证，验证后立即丢弃，任何实体都不保存）
    /// </summary>
    public string Password
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端 IP
    /// </summary>
    public string Ip
    {
        get;
        set;
    }

    /// <summary>
    /// 是否本机
    /// </summary>
    public bool IsLocal
    {
        get;
        set;
    }
}

/// <summary>
/// 令牌端点请求（授权码兑换与刷新共用）。
/// </summary>
public sealed class Oauth21TokenRequest
{
    /// <summary>
    /// 授权类型（authorization_code / refresh_token）
    /// </summary>
    public string GrantType
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端标识
    /// </summary>
    public string ClientId
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端密钥（公开客户端为空）
    /// </summary>
    public string ClientSecret
    {
        get;
        set;
    }

    /// <summary>
    /// 授权码（authorization_code 时使用）
    /// </summary>
    public string Code
    {
        get;
        set;
    }

    /// <summary>
    /// PKCE 的 code_verifier
    /// </summary>
    public string CodeVerifier
    {
        get;
        set;
    }

    /// <summary>
    /// 重定向地址（须与授权时一致）
    /// </summary>
    public string RedirectUri
    {
        get;
        set;
    }

    /// <summary>
    /// 刷新令牌（refresh_token 时使用）
    /// </summary>
    public string RefreshToken
    {
        get;
        set;
    }

    /// <summary>
    /// 访问令牌的有效期
    /// </summary>
    public TimeSpan AccessTokenLifetime
    {
        get;
        set;
    }

    /// <summary>
    /// 刷新令牌的有效期
    /// </summary>
    public TimeSpan RefreshTokenLifetime
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端 IP（用于建立平台会话）
    /// </summary>
    public string Ip
    {
        get;
        set;
    }

    /// <summary>
    /// 是否本机（用于建立平台会话）
    /// </summary>
    public bool IsLocal
    {
        get;
        set;
    }
}

/// <summary>
/// OAuth 令牌对。
/// </summary>
public sealed class Oauth21TokenPair
{
    /// <summary>
    /// 访问令牌明文
    /// </summary>
    public string AccessToken
    {
        get;
        set;
    }

    /// <summary>
    /// 刷新令牌明文
    /// </summary>
    public string RefreshToken
    {
        get;
        set;
    }

    /// <summary>
    /// 令牌类型，固定为 Bearer
    /// </summary>
    public string TokenType
    {
        get;
        set;
    }

    /// <summary>
    /// 访问令牌有效期（秒）
    /// </summary>
    public int ExpiresIn
    {
        get;
        set;
    }

    /// <summary>
    /// 授权范围
    /// </summary>
    public string Scope
    {
        get;
        set;
    }
}

/// <summary>
/// 访问令牌的解析结果。
/// </summary>
public sealed class Oauth21TokenInfo
{
    /// <summary>
    /// 访问令牌标识
    /// </summary>
    public Comb Id
    {
        get;
        set;
    }

    /// <summary>
    /// 平台会话标识（Identity.Id），过滤器据此还原身份
    /// </summary>
    public Comb IdentityId
    {
        get;
        set;
    }

    /// <summary>
    /// 登录账号标识
    /// </summary>
    public Comb LoginableId
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端标识
    /// </summary>
    public string ClientId
    {
        get;
        set;
    }

    /// <summary>
    /// 授权范围
    /// </summary>
    public string Scope
    {
        get;
        set;
    }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTimeOffset ExpiresAt
    {
        get;
        set;
    }
}

/// <summary>
/// 动态客户端注册的请求（RFC 7591）。
/// </summary>
public sealed class Oauth21ClientRegistrationRequest
{
    /// <summary>
    /// 客户端名称
    /// </summary>
    public string ClientName
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的重定向地址集合
    /// </summary>
    public IList<string> RedirectUris
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的授权类型集合
    /// </summary>
    public IList<string> GrantTypes
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的授权范围
    /// </summary>
    public string Scope
    {
        get;
        set;
    }

    /// <summary>
    /// 是否生成客户端密钥（公开客户端为 false）
    /// </summary>
    public bool GenerateSecret
    {
        get;
        set;
    }
}

/// <summary>
/// 动态客户端注册的结果（密钥只在本次返回中出现）。
/// </summary>
public sealed class Oauth21ClientRegistration
{
    /// <summary>
    /// 客户端标识
    /// </summary>
    public string ClientId
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端密钥明文（公开客户端为空）
    /// </summary>
    public string ClientSecret
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端名称
    /// </summary>
    public string ClientName
    {
        get;
        set;
    }

    /// <summary>
    /// 注册时间
    /// </summary>
    public DateTimeOffset CreatedAt
    {
        get;
        set;
    }
}

/// <summary>
/// 已注册客户端的信息。
/// </summary>
public sealed class Oauth21ClientInfo
{
    /// <summary>
    /// 客户端标识
    /// </summary>
    public string ClientId
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端密钥摘要（公开客户端为空）
    /// </summary>
    public string ClientSecretHash
    {
        get;
        set;
    }

    /// <summary>
    /// 客户端名称
    /// </summary>
    public string ClientName
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的重定向地址集合
    /// </summary>
    public IList<string> RedirectUris
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的授权类型集合
    /// </summary>
    public IList<string> GrantTypes
    {
        get;
        set;
    }

    /// <summary>
    /// 允许的授权范围
    /// </summary>
    public string Scope
    {
        get;
        set;
    }
}
