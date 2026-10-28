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
using Ea.Authentication;
using Ea.Meta;

namespace Ea.Oauth21;

/// <summary>
/// OAuth 2.1 令牌服务。
/// <para>
/// 维护两层凭据：
/// <list type="number">
/// <item><description>平台会话 —— 由 <see cref="IIdentityService.Login"/> 以 <see cref="Ea.Mcp.McpClient"/>
/// 建立，用 <see cref="Identity.Id"/> 把 OAuth 身份映射回平台会话；</description></item>
/// <item><description>MCP 自己签发的 OAuth 访问令牌与刷新令牌 —— 发给 WorkBuddy 等外部客户端。</description></item>
/// </list>
/// 刷新令牌一律轮换：每次刷新后旧令牌立即失效。
/// </para>
/// </summary>
public interface IOauth21TokenService : IService
{
    /// <summary>
    /// 校验登录名与密码（一次性，密码随即丢弃），返回登录账号标识；不写入任何数据。
    /// <para>
    /// 授权端点用它完成身份验证。平台会话与 OAuth 令牌只在令牌端点
    /// （<see cref="RedeemAuthorizationCode"/>）创建，授权端点不留痕。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">登录凭据。</param>
    /// <returns>登录账号标识。</returns>
    /// <exception cref="Oauth21Exception">凭据无效时抛出 access_denied。</exception>
    Comb AuthenticateCredential(IRunningContext runningContext, Oauth21CredentialRequest request);

    /// <summary>
    /// 确保 <see cref="Ea.Mcp.McpClient"/> 名下的平台会话存在，并返回该会话。
    /// <para>
    /// 同一（登录账号、用户、McpClient、空补充键）只会有一条会话，重复调用复用既有会话，
    /// 不会堆积；浏览器会话因客户端键不同而不受影响。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="ip">客户端 IP。</param>
    /// <param name="isLocal">是否本机。</param>
    /// <returns>平台会话。</returns>
    Identity EnsureMcpSession(IRunningContext runningContext, Comb loginableId, string ip, bool isLocal);

    /// <summary>
    /// 动态注册一个客户端；客户端密钥只在本次返回中出现，库中只保存摘要。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">注册请求。</param>
    /// <returns>注册结果。</returns>
    Oauth21ClientRegistration RegisterClient(IRunningContext runningContext, Oauth21ClientRegistrationRequest request);

    /// <summary>
    /// 按客户端标识查找已注册且未停用的客户端。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="client">客户端信息。</param>
    /// <returns>找到时返回 true。</returns>
    bool TryGetClient(IRunningContext runningContext, string clientId, out Oauth21ClientInfo client);

    /// <summary>
    /// 签发一次性授权码（只保存摘要）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="redirectUri">重定向地址。</param>
    /// <param name="codeChallenge">PKCE 的 code_challenge（S256）。</param>
    /// <param name="scope">授权范围。</param>
    /// <param name="lifetime">有效期。</param>
    /// <returns>授权码明文。</returns>
    string IssueAuthorizationCode(IRunningContext runningContext, string clientId, Comb loginableId, string redirectUri, string codeChallenge, string scope, TimeSpan lifetime);

    /// <summary>
    /// 用授权码换取令牌对（校验 PKCE S256，授权码一次性作废），并确保平台会话存在。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">令牌请求。</param>
    /// <returns>令牌对。</returns>
    /// <exception cref="Oauth21Exception">协议校验失败时抛出（如 invalid_grant）。</exception>
    Oauth21TokenPair RedeemAuthorizationCode(IRunningContext runningContext, Oauth21TokenRequest request);

    /// <summary>
    /// 用刷新令牌换取新的令牌对，并轮换刷新令牌（旧令牌立即吊销）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">令牌请求。</param>
    /// <returns>令牌对。</returns>
    /// <exception cref="Oauth21Exception">刷新令牌已吊销、已轮换或已过期时抛出 invalid_grant。</exception>
    Oauth21TokenPair RefreshToken(IRunningContext runningContext, Oauth21TokenRequest request);

    /// <summary>
    /// 校验访问令牌，并解析出关联的平台会话标识。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="accessToken">访问令牌明文。</param>
    /// <param name="info">解析结果。</param>
    /// <returns>访问令牌有效时返回 true。</returns>
    bool TryValidateAccessToken(IRunningContext runningContext, string accessToken, out Oauth21TokenInfo info);

    /// <summary>
    /// 吊销指定登录账号的全部访问令牌与刷新令牌（用于平台会话失效时）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="reason">吊销原因。</param>
    /// <returns>吊销的令牌数量。</returns>
    int RevokeTokensOfUser(IRunningContext runningContext, Comb loginableId, string reason);
}
