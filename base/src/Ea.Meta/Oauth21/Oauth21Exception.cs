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

namespace Ea.Oauth21;

/// <summary>
/// OAuth 2.1 协议级错误，对应 RFC 6749 第 5.2 节的错误码。
/// </summary>
public sealed class Oauth21Exception : EaException
{
    /// <summary>
    /// OAuth 2.1 协议级错误。
    /// </summary>
    /// <param name="error">错误码，取值见 <see cref="Oauth21Error"/>。</param>
    /// <param name="description">面向调用方的说明。</param>
    public Oauth21Exception(string error, string description)
        : base(description)
    {
        Error = error;
    }

    /// <summary>
    /// 错误码。
    /// </summary>
    public string Error
    {
        get;
    }

    /// <summary>
    /// 错误说明。
    /// </summary>
    public string ErrorDescription
    {
        get { return Message; }
    }
}

/// <summary>
/// OAuth 2.1 的错误码常量（RFC 6749 与 RFC 7636）。
/// </summary>
public static class Oauth21Error
{
    /// <summary>
    /// 请求缺少必需参数、包含非法参数或参数重复。
    /// </summary>
    public const string InvalidRequest = "invalid_request";

    /// <summary>
    /// 客户端认证失败。
    /// </summary>
    public const string InvalidClient = "invalid_client";

    /// <summary>
    /// 授权码或刷新令牌无效、已过期、已吊销或已使用。
    /// </summary>
    public const string InvalidGrant = "invalid_grant";

    /// <summary>
    /// 客户端无权使用该授权类型。
    /// </summary>
    public const string UnauthorizedClient = "unauthorized_client";

    /// <summary>
    /// 不支持的授权类型。
    /// </summary>
    public const string UnsupportedGrantType = "unsupported_grant_type";

    /// <summary>
    /// 请求的授权范围非法。
    /// </summary>
    public const string InvalidScope = "invalid_scope";

    /// <summary>
    /// 资源所有者拒绝授权。
    /// </summary>
    public const string AccessDenied = "access_denied";

    /// <summary>
    /// 不支持的响应类型。
    /// </summary>
    public const string UnsupportedResponseType = "unsupported_response_type";

    /// <summary>
    /// 服务器内部错误。
    /// </summary>
    public const string ServerError = "server_error";
}
