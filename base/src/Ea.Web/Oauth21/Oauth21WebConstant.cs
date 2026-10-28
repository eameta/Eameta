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

namespace Ea.Web.Oauth21;

/// <summary>
/// OAuth 2.1 端点相关的常量。
/// </summary>
internal static class Oauth21WebConstant
{
    /// <summary>
    /// 受保护资源的路径（MCP 服务）。
    /// </summary>
    internal const string McpPath = "/mcp";

    /// <summary>
    /// 授权端点路径。
    /// </summary>
    internal const string AuthorizePath = "/oauth/authorize";

    /// <summary>
    /// 令牌端点路径。
    /// </summary>
    internal const string TokenPath = "/oauth/token";

    /// <summary>
    /// 动态客户端注册端点路径。
    /// </summary>
    internal const string RegisterPath = "/oauth/register";

    /// <summary>
    /// 受保护资源元数据路径（RFC 9728）。
    /// </summary>
    internal const string ProtectedResourcePath = "/.well-known/oauth-protected-resource";

    /// <summary>
    /// 授权服务器元数据路径（RFC 8414）。
    /// </summary>
    internal const string AuthorizationServerPath = "/.well-known/oauth-authorization-server";

    /// <summary>
    /// 授权范围：只读访问平台数据。
    /// </summary>
    internal const string ScopeRead = "ea.read";

    /// <summary>
    /// 授权类型：授权码。
    /// </summary>
    internal const string GrantTypeAuthorizationCode = "authorization_code";

    /// <summary>
    /// 授权类型：刷新令牌。
    /// </summary>
    internal const string GrantTypeRefreshToken = "refresh_token";

    /// <summary>
    /// PKCE 校验方法：S256（只接受该方法，明确拒绝 plain）。
    /// </summary>
    internal const string CodeChallengeMethodS256 = "S256";

    /// <summary>
    /// 令牌类型。
    /// </summary>
    internal const string TokenTypeBearer = "Bearer";

    /// <summary>
    /// 平台会话失效时写入 <c>error_description</c> 的取值，便于客户端区分两类 401。
    /// </summary>
    internal const string PlatformSessionExpired = "erp_session_expired";

    /// <summary>
    /// 授权页提交时表示「以当前平台会话授权」的标记参数名（值为 <c>"1"</c> 时复用会话，否则走登录名密码）。
    /// <para>
    /// 只由授权确认页的按钮提交，服务端据此决定是否免密；<b>会话本身一律在服务端重新解析</b>，
    /// 不读取本参数以外的任何身份值。
    /// </para>
    /// </summary>
    internal const string UseSessionParameterName = "use_session";
}
