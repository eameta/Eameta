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
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Ea.Authentication;
using Ea.Oauth21;
using Ea.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Ea.Web.Oauth21;

/// <summary>
/// OAuth 2.1 授权服务器的统一 HTTP 入口。
/// <para>
/// 承载发现端点、动态客户端注册、授权端点与令牌端点。选择 MVC 控制器而不是平台的
/// ResponderMold 页面体系，是因为这些是<b>协议端点</b>，不应进入可配置页面/模版体系；
/// 与 <c>SseController</c> 的承载方式一致。
/// </para>
/// <para>
/// <b>不提供 jwks.json</b>：本实现签发的访问令牌是不透明串（随机值 + SHA-256 摘要落库），
/// 不存在可发布的 JWT 签名公钥，因此授权服务器元数据中也不输出 <c>jwks_uri</c>。
/// </para>
/// <para>
/// <b>授权端点的两种形态</b>：请求里带有效的<b>显式平台会话</b>（<c>ea_session</c> Cookie 或同名查询参数）时，
/// 渲染授权<b>确认页</b>——显示当前登录身份与授权对象，用户点一次「以当前身份继续授权」即完成授权（免密）；
/// 否则渲染登录名/密码页。已登录也一样要用户点一次，是为了防止“静默授权”：授权码会落到客户端注册的
/// <c>redirect_uri</c> 上，若服务端仅凭 Cookie 就自动签发，任何第三方注册的客户端都能用一次跨站导航
/// 拿走该用户的访问令牌。
/// </para>
/// <para>
/// 会话一律在服务端从<b>请求本身</b>重新解析（见 <see cref="TryGetSignedInUser"/>），只认请求显式携带的
/// 会话标识；<b>不采用</b> <c>RequestAuthenticator</c> 那套「按请求 IP 的缺省身份免登录」兜底——
/// 那一条会真的建出带标识的会话，等于把「免登录环境」整体放开为「免密授权」。
/// </para>
/// <para>
/// <b>版本演进</b>：本类即 <c>Oauth21</c> 接管 <c>/.well-known/oauth-*</c> 与 <c>/oauth/*</c>
/// 这批<b>协议固定路径</b>的唯一替换点。将来若需 OAuth 2.2，应并列新增
/// <c>Oauth22</c> 的实体/服务/控制器，由配置决定谁接管这批路径——固定路径无法靠
/// <c>/oauth2.2/</c> 这类前缀绕开（客户端按 issuer 推导它们）。
/// </para>
/// </summary>
[ApiController]
public sealed class Oauth21Controller : ControllerBase
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 是否启用 OAuth 2.1 端点（配置节 <c>Oauth21:Enable</c>，缺省启用）。
    /// <para>
    /// 这是版本演进的切换点：将来新增 Oauth22 时，用它决定由哪个版本接管
    /// <c>/.well-known/oauth-*</c> 与 <c>/oauth/*</c> 这批协议固定路径。
    /// </para>
    /// </summary>
    private readonly bool enabled;

    /// <summary>
    /// 访问令牌有效期（配置节 <c>Oauth21:AccessTokenLifetimeSeconds</c>，缺省 1 小时）。
    /// </summary>
    private readonly TimeSpan accessTokenLifetime;

    /// <summary>
    /// 刷新令牌有效期（配置节 <c>Oauth21:RefreshTokenLifetimeSeconds</c>，缺省 30 天）。
    /// </summary>
    private readonly TimeSpan refreshTokenLifetime;

    /// <summary>
    /// 授权码有效期（配置节 <c>Oauth21:AuthorizationCodeLifetimeSeconds</c>，缺省 60 秒）。
    /// </summary>
    private readonly TimeSpan authorizationCodeLifetime;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="configuration"></param>
    public Oauth21Controller(IConfiguration configuration)
    {
        ArgumentValidation.CheckNull(nameof(configuration), configuration);

        IConfigurationSection section = configuration.GetSection("Oauth21");
        enabled = !string.Equals(section["Enable"], "false", StringComparison.OrdinalIgnoreCase);
        accessTokenLifetime = ReadLifetime(section, "AccessTokenLifetimeSeconds", TimeSpan.FromHours(1));
        refreshTokenLifetime = ReadLifetime(section, "RefreshTokenLifetimeSeconds", TimeSpan.FromDays(30));
        authorizationCodeLifetime = ReadLifetime(section, "AuthorizationCodeLifetimeSeconds", TimeSpan.FromSeconds(60));
    }

    #region 发现端点

    /// <summary>
    /// 受保护资源元数据（RFC 9728）。
    /// </summary>
    [HttpGet(Oauth21WebConstant.ProtectedResourcePath)]
    public async Task GetProtectedResource()
    {
        if (!await EnterRequestAsync().ConfigureAwait(false))
        {
            return;
        }

        string baseUrl = Oauth21WebUtility.GetBaseUrl(Request);
        Dictionary<string, object> payload = new Dictionary<string, object>
        {
            { "resource", baseUrl + Oauth21WebConstant.McpPath },
            { "authorization_servers", new object[] { baseUrl } },
            { "bearer_methods_supported", new object[] { "header" } },
            { "scopes_supported", new object[] { Oauth21WebConstant.ScopeRead } },
        };

        await Oauth21WebUtility.WriteJsonAsync(Response, 200, payload).ConfigureAwait(false);
    }

    /// <summary>
    /// 授权服务器元数据（RFC 8414）。
    /// <para><c>code_challenge_methods_supported</c> 只声明 S256，且不输出 <c>jwks_uri</c>。</para>
    /// </summary>
    [HttpGet(Oauth21WebConstant.AuthorizationServerPath)]
    public async Task GetAuthorizationServer()
    {
        if (!await EnterRequestAsync().ConfigureAwait(false))
        {
            return;
        }

        string baseUrl = Oauth21WebUtility.GetBaseUrl(Request);
        Dictionary<string, object> payload = new Dictionary<string, object>
        {
            { "issuer", baseUrl },
            { "authorization_endpoint", baseUrl + Oauth21WebConstant.AuthorizePath },
            { "token_endpoint", baseUrl + Oauth21WebConstant.TokenPath },
            { "registration_endpoint", baseUrl + Oauth21WebConstant.RegisterPath },
            { "response_types_supported", new object[] { "code" } },
            {
                "grant_types_supported", new object[]
                {
                    Oauth21WebConstant.GrantTypeAuthorizationCode,
                    Oauth21WebConstant.GrantTypeRefreshToken,
                }
            },
            { "code_challenge_methods_supported", new object[] { Oauth21WebConstant.CodeChallengeMethodS256 } },
            { "token_endpoint_auth_methods_supported", new object[] { "none", "client_secret_post" } },
            { "scopes_supported", new object[] { Oauth21WebConstant.ScopeRead } },
        };

        await Oauth21WebUtility.WriteJsonAsync(Response, 200, payload).ConfigureAwait(false);
    }

    #endregion

    #region 动态客户端注册（RFC 7591）

    /// <summary>
    /// 动态注册客户端；客户端密钥只在本次响应中出现一次。
    /// </summary>
    [HttpPost(Oauth21WebConstant.RegisterPath)]
    public async Task Register()
    {
        if (!await EnterRequestAsync().ConfigureAwait(false))
        {
            return;
        }

        try
        {
            Oauth21ClientRegistrationRequest request = await ReadRegistrationRequestAsync().ConfigureAwait(false);
            Oauth21ClientRegistration registration;
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(Register)))
            {
                registration = runningContext.Service<IOauth21TokenService>().RegisterClient(runningContext, request);
            }

            string baseUrl = Oauth21WebUtility.GetBaseUrl(Request);
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "client_id", registration.ClientId },
                { "client_name", registration.ClientName },
                { "redirect_uris", request.RedirectUris },
                { "grant_types", request.GrantTypes },
                { "scope", request.Scope },
                { "token_endpoint_auth_method", registration.ClientSecret == null ? "none" : "client_secret_post" },
                { "registration_client_uri", baseUrl + Oauth21WebConstant.RegisterPath },
                { "client_id_issued_at", (long)registration.CreatedAt.ToUnixTimeSeconds() },
            };
            if (registration.ClientSecret != null)
            {
                payload["client_secret"] = registration.ClientSecret;
            }

            await Oauth21WebUtility.WriteJsonAsync(Response, 201, payload).ConfigureAwait(false);
        }
        catch (Oauth21Exception ex)
        {
            await Oauth21WebUtility.WriteErrorAsync(Response, 400, ex.Error, ex.ErrorDescription).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            await Oauth21WebUtility.WriteErrorAsync(Response, 500, Oauth21Error.ServerError, ex.Message).ConfigureAwait(false);
        }
    }

    #endregion

    #region 授权端点

    /// <summary>
    /// 授权端点（GET）：渲染自包含的登录页（登录即授权，无独立同意页）。
    /// </summary>
    [HttpGet(Oauth21WebConstant.AuthorizePath)]
    public async Task AuthorizeByGet()
    {
        await ProcessAuthorize(false);
    }

    /// <summary>
    /// 授权端点（POST）：做一次性的平台身份验证，通过后签发授权码并重定向回客户端。
    /// </summary>
    [HttpPost(Oauth21WebConstant.AuthorizePath)]
    public async Task AuthorizeByPost()
    {
        await ProcessAuthorize(true);
    }

    #endregion

    #region 令牌端点

    /// <summary>
    /// 令牌端点：支持 authorization_code 与 refresh_token。
    /// </summary>
    [HttpPost(Oauth21WebConstant.TokenPath)]
    public async Task Token()
    {
        if (!await EnterRequestAsync().ConfigureAwait(false))
        {
            return;
        }

        string grantType = ReadParameter("grant_type");

        try
        {
            Oauth21TokenPair pair;
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(Token)))
            {
                IOauth21TokenService service = runningContext.Service<IOauth21TokenService>();
                Oauth21TokenRequest request = ReadTokenRequest(grantType);

                switch (grantType)
                {
                    case Oauth21WebConstant.GrantTypeAuthorizationCode:
                        pair = service.RedeemAuthorizationCode(runningContext, request);
                        break;

                    case Oauth21WebConstant.GrantTypeRefreshToken:
                        pair = service.RefreshToken(runningContext, request);
                        break;

                    default:
                        throw new Oauth21Exception(Oauth21Error.UnsupportedGrantType,
                            "只支持 authorization_code 与 refresh_token。");
                }
            }

            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "access_token", pair.AccessToken },
                { "token_type", pair.TokenType ?? Oauth21WebConstant.TokenTypeBearer },
                { "expires_in", pair.ExpiresIn },
                { "refresh_token", pair.RefreshToken },
            };
            if (!string.IsNullOrEmpty(pair.Scope))
            {
                payload["scope"] = pair.Scope;
            }

            await Oauth21WebUtility.WriteJsonAsync(Response, 200, payload).ConfigureAwait(false);
        }
        catch (Oauth21Exception ex)
        {
            // 刷新令牌已吊销 / 已轮换 / 已过期时返回 invalid_grant，促使客户端触发完整重新授权。
            await Oauth21WebUtility.WriteErrorAsync(Response, 400, ex.Error, ex.ErrorDescription).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            await Oauth21WebUtility.WriteErrorAsync(Response, 500, Oauth21Error.ServerError, ex.Message).ConfigureAwait(false);
        }
    }

    #endregion

    #region 授权端点实现

    /// <summary>
    /// 处理授权请求。
    /// </summary>
    /// <param name="isSubmit">是否为授权页提交。</param>
    private async Task ProcessAuthorize(bool isSubmit)
    {
        if (!await EnterRequestAsync().ConfigureAwait(false))
        {
            return;
        }

        string clientId = ReadParameter("client_id");
        string redirectUri = ReadParameter("redirect_uri");
        string responseType = ReadParameter("response_type");
        string codeChallenge = ReadParameter("code_challenge");
        string codeChallengeMethod = ReadParameter("code_challenge_method");
        string scope = ReadParameter("scope");
        string state = ReadParameter("state");

        // 1. 客户端与重定向地址不合法时不能重定向（防止开放重定向），直接返回错误。
        Oauth21ClientInfo client;
        using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(ProcessAuthorize)))
        {
            if (!runningContext.Service<IOauth21TokenService>().TryGetClient(runningContext, clientId, out client))
            {
                await Oauth21WebUtility.WriteErrorAsync(Response, 400, Oauth21Error.InvalidRequest, "未知的 client_id。").ConfigureAwait(false);
                return;
            }
        }

        if (!Oauth21WebUtility.ContainsIgnoreCase(client.RedirectUris, redirectUri))
        {
            await Oauth21WebUtility.WriteErrorAsync(Response, 400, Oauth21Error.InvalidRequest, "redirect_uri 未在客户端注册。").ConfigureAwait(false);
            return;
        }

        // 2. 其余校验失败按 RFC 6749 第 4.1.2.1 节带 error 重定向回客户端。
        try
        {
            if (!string.Equals(responseType, "code", StringComparison.Ordinal))
            {
                throw new Oauth21Exception(Oauth21Error.UnsupportedResponseType, "只支持 response_type=code。");
            }

            // 强制 PKCE：必须显式声明 S256。
            if (string.IsNullOrEmpty(codeChallengeMethod)
                || !string.Equals(codeChallengeMethod, Oauth21WebConstant.CodeChallengeMethodS256, StringComparison.OrdinalIgnoreCase))
            {
                throw new Oauth21Exception(Oauth21Error.InvalidRequest, "必须使用 PKCE 且 code_challenge_method=S256，不接受 plain。");
            }

            if (string.IsNullOrEmpty(codeChallenge))
            {
                throw new Oauth21Exception(Oauth21Error.InvalidRequest, "缺少 code_challenge。");
            }

            if (!Oauth21WebUtility.ContainsIgnoreCase(client.GrantTypes, Oauth21WebConstant.GrantTypeAuthorizationCode))
            {
                throw new Oauth21Exception(Oauth21Error.UnauthorizedClient, "客户端未注册 authorization_code 授权类型。");
            }

            if (isSubmit)
            {
                await SubmitAuthorize(clientId, redirectUri, codeChallenge, scope, state);
                return;
            }

            // 请求自带有效平台会话时用确认页免密授权（仍需用户点一次），未登录仍走登录名/密码页。
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(ProcessAuthorize)))
            {
                if (TryGetSignedInUser(runningContext, out Comb loginableId, out string loginName))
                {
                    Logger.Info($"OAuth 授权端点检测到已登录会话，渲染确认页。ClientId={clientId}, LoginableId={loginableId}, LoginName={loginName}");
                    await WriteAuthorizationConfirmPage(clientId, client.ClientName, redirectUri, codeChallenge, scope, state, loginName);
                    return;
                }
            }

            await WriteAuthorizationPage(clientId, redirectUri, codeChallenge, scope, state, null);
        }
        catch (Oauth21Exception ex)
        {
            await WriteAuthorizeError(redirectUri, state, ex.Error, ex.ErrorDescription);
        }
    }

    /// <summary>
    /// 处理授权页提交。
    /// <para>
    /// 两条路径：确认页的「以当前身份继续授权」免密复用平台会话（见 <see cref="SubmitAuthorizeWithSession"/>）；
    /// 其余情况（含确认页的「用其它账号登录」）验证登录名与密码后再签发授权码。两条路径最终都签发授权码交回客户端。
    /// </para>
    /// </summary>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="redirectUri">重定向地址。</param>
    /// <param name="codeChallenge">PKCE 的 code_challenge。</param>
    /// <param name="scope">授权范围。</param>
    /// <param name="state">客户端状态值。</param>
    private async Task SubmitAuthorize(string clientId, string redirectUri, string codeChallenge, string scope, string state)
    {
        if (IsUseSessionSubmission())
        {
            await SubmitAuthorizeWithSession(clientId, redirectUri, codeChallenge, scope, state);
            return;
        }

        string loginName = ReadParameter("login_name");
        string password = ReadParameter("password");

        Comb loginableId;
        try
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(SubmitAuthorize)))
            {
                Oauth21CredentialRequest credentialRequest = new Oauth21CredentialRequest
                {
                    LoginName = loginName,
                    Password = password,
                    Ip = HttpContext.Connection.RemoteIpAddress == null
                        ? null
                        : HttpContext.Connection.RemoteIpAddress.ToString(),
                    IsLocal = HttpContext.Connection.RemoteIpAddress == null
                        ? false
                        : System.Net.IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress),
                };

                // 只做一次性身份验证，不写入任何数据；平台会话与令牌在令牌端点创建。
                loginableId = runningContext.Service<IOauth21TokenService>()
                    .AuthenticateCredential(runningContext, credentialRequest);
            }
        }
        catch (Oauth21Exception ex)
        {
            // 凭据错误：回显授权页并提示，不重定向（避免把错误码交给不可信客户端）。
            await WriteAuthorizationPage(clientId, redirectUri, codeChallenge, scope, state, ex.ErrorDescription);
            return;
        }

        string code;
        using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(SubmitAuthorize)))
        {
            code = runningContext.Service<IOauth21TokenService>().IssueAuthorizationCode(
                runningContext, clientId, loginableId, redirectUri, codeChallenge, scope, authorizationCodeLifetime);
        }

        await WriteAuthorizeResponse(redirectUri, state, code);
    }

    /// <summary>
    /// 处理确认页提交：以当前平台会话（免密）签发授权码。
    /// <para>
    /// <b>会话只从请求本身解析</b>：与 GET 渲染确认页时是同一条判定（<see cref="TryGetSignedInUser"/>），
    /// 不接受任何客户端提交的身份或会话值（确认页表单里也不存在这类字段）。在提交时重新解析很关键：
    /// 页面停留期间用户可能已在别处登出或被顶号，那种情况下必须回落到密码页，而不是凭 POST 内容放行。
    /// </para>
    /// <para>
    /// 另加一道提交来源校验（<see cref="IsTrustedSessionSubmission"/>）：会话 Cookie 未显式设置
    /// <c>SameSite</c>，浏览器按 <c>Lax</c> 处理，跨站 POST 本就不会带上 Cookie；这里再按浏览器给出的
    /// 来源标记显式拦一次，两道叠加。
    /// </para>
    /// </summary>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="redirectUri">重定向地址。</param>
    /// <param name="codeChallenge">PKCE 的 code_challenge。</param>
    /// <param name="scope">授权范围。</param>
    /// <param name="state">客户端状态值。</param>
    private async Task SubmitAuthorizeWithSession(string clientId, string redirectUri, string codeChallenge, string scope, string state)
    {
        if (!IsTrustedSessionSubmission())
        {
            Logger.Warn($"OAuth 授权拒绝来源不可信的会话复用提交。ClientId={clientId}, Origin={Request.Headers["Origin"]}, SecFetchSite={Request.Headers["Sec-Fetch-Site"]}");
            await WriteAuthorizationPage(clientId, redirectUri, codeChallenge, scope, state, "提交来源不可信，请输入登录名和密码。");
            return;
        }

        string code;
        using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(SubmitAuthorizeWithSession)))
        {
            if (!TryGetSignedInUser(runningContext, out Comb loginableId, out string loginName))
            {
                // 会话已失效（登出、被顶号、超时）：回显密码页，不重定向（与凭据错误同一处置）。
                await WriteAuthorizationPage(clientId, redirectUri, codeChallenge, scope, state, "登录状态已失效，请重新输入登录名和密码。");
                return;
            }

            Logger.Info($"OAuth 授权复用平台会话签发授权码。ClientId={clientId}, LoginableId={loginableId}, LoginName={loginName}");

            code = runningContext.Service<IOauth21TokenService>().IssueAuthorizationCode(
                runningContext, clientId, loginableId, redirectUri, codeChallenge, scope, authorizationCodeLifetime);
        }

        await WriteAuthorizeResponse(redirectUri, state, code);
    }

    /// <summary>
    /// 把授权码交回客户端（标准回调走 302，自定义协议回调走带提示的中间页）。
    /// </summary>
    /// <param name="redirectUri">重定向地址。</param>
    /// <param name="state">客户端状态值。</param>
    /// <param name="code">授权码明文。</param>
    private async Task WriteAuthorizeResponse(string redirectUri, string state, string code)
    {
        StringBuilder url = new StringBuilder(redirectUri);
        url.Append(redirectUri.IndexOf('?') >= 0 ? '&' : '?');
        url.Append("code=").Append(Uri.EscapeDataString(code));
        if (!string.IsNullOrEmpty(state))
        {
            url.Append("&state=").Append(Uri.EscapeDataString(state));
        }

        // http/https 回调照旧走 302（客户端本地服务会接管页面）。
        // 自定义协议（如 workbuddy://）浏览器收到 302 不会导航，只会把协议交给操作系统唤起客户端，
        // 页面停在原地看起来像“没反应”，因此改用带提示的中间页。
        if (IsStandardCallback(redirectUri))
        {
            Response.Redirect(url.ToString());
            return;
        }

        await WriteAuthorizationSuccessPage(url.ToString()).ConfigureAwait(false);
    }

    /// <summary>
    /// 本次提交是否来自确认页的「以当前身份继续授权」按钮。
    /// </summary>
    /// <returns>是时返回 true。</returns>
    private bool IsUseSessionSubmission()
    {
        return string.Equals(ReadParameter(Oauth21WebConstant.UseSessionParameterName), "1", StringComparison.Ordinal);
    }

    /// <summary>
    /// 会话复用提交的来源校验：按浏览器给出的来源标记判断是否同站；缺标记时放行到服务端会话解析那一步。
    /// <para>
    /// 放行的理由：不带 <c>Sec-Fetch-*</c> 的老浏览器与非浏览器客户端（脚本、探测工具）本来就发不出携带
    /// 会话 Cookie 的跨站 POST（<c>SameSite=Lax</c> 不随跨站 POST 发送），真正起作用的是紧随其后的会话解析；
    /// 带标记时按标记硬拦，避免依赖浏览器默认值。
    /// </para>
    /// </summary>
    /// <returns>可信时返回 true。</returns>
    private bool IsTrustedSessionSubmission()
    {
        string secFetchSite = Request.Headers["Sec-Fetch-Site"];
        if (!string.IsNullOrEmpty(secFetchSite))
        {
            return string.Equals(secFetchSite, "same-origin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(secFetchSite, "same-site", StringComparison.OrdinalIgnoreCase)
                || string.Equals(secFetchSite, "none", StringComparison.OrdinalIgnoreCase);
        }

        string origin = Request.Headers["Origin"];
        if (string.IsNullOrEmpty(origin))
        {
            return true;
        }

        return string.Equals(origin.TrimEnd('/'), Oauth21WebUtility.GetBaseUrl(Request), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 判断回调地址是否为浏览器可直接导航的标准地址（http/https）。
    /// </summary>
    /// <param name="redirectUri">回调地址。</param>
    /// <returns>是 http/https 时返回 true；无法解析时也返回 true（按原有 302 行为处理）。</returns>
    private static bool IsStandardCallback(string redirectUri)
    {
        Uri uri;
        if (string.IsNullOrEmpty(redirectUri)
            || !Uri.TryCreate(redirectUri, UriKind.Absolute, out uri))
        {
            return true;
        }

        return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
    }

    /// <summary>
    /// 渲染授权成功页（用于自定义协议回调）。
    /// <para>
    /// 自定义协议无法被浏览器直接导航，因此这里返回一个带提示的中间页：由
    /// <c>meta refresh</c> 发起跳转，并用一段读 <c>&lt;a&gt;</c> 的内联脚本兜底；两者指向同一个回调
    /// 地址，用户也可手动点击。授权码只出现在跳转地址里，不显示在页面正文。
    /// </para>
    /// </summary>
    /// <param name="location">授权码回调地址（已含 code 与 state）。</param>
    private async Task WriteAuthorizationSuccessPage(string location)
    {
        string escaped = EscapeHtml(location);

        StringBuilder html = new StringBuilder();
        html.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\" />");
        html.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        html.Append("<meta http-equiv=\"refresh\" content=\"0;url=").Append(escaped).Append("\" />");
        html.Append("<title>授权成功</title><style>");
        html.Append("body{font-family:system-ui,Segoe UI,Arial,sans-serif;background:#f5f6f8;margin:0;padding:40px}");
        html.Append(".card{max-width:380px;margin:0 auto;background:#fff;border-radius:8px;padding:28px;box-shadow:0 2px 12px rgba(0,0,0,.08)}");
        html.Append("h1{font-size:18px;margin:0 0 18px}");
        html.Append(".ok{background:#e8f5e9;color:#1b5e20;border-radius:4px;padding:9px 10px;font-size:13px;margin-bottom:10px}");
        html.Append("</style></head><body><div class=\"card\"><h1>授权成功</h1>");
        html.Append("<div class=\"ok\">身份认证成功，已授权本 MCP 访问。正在返回客户端…</div>");
        html.Append("<p style=\"font-size:13px;color:#555\">若浏览器没有自动跳转，请");
        html.Append("<a id=\"oauth21-continue\" href=\"").Append(escaped).Append("\">点击这里</a>。</p>");
        html.Append("<p style=\"font-size:12px;color:#888;margin-top:16px\">本页可以安全关闭。</p>");
        html.Append("<script>location.href=document.getElementById('oauth21-continue').href;</script>");
        html.Append("</div></body></html>");

        await Oauth21WebUtility.WriteHtmlAsync(Response, html.ToString()).ConfigureAwait(false);
    }

    /// <summary>
    /// 取当前请求携带的<b>显式平台会话</b>所对应的登录账号（免密授权用）。
    /// <para>
    /// 只认请求自带的两条会话通道：查询参数与 Cookie（名字取平台认证配置，默认 <c>ea_session</c>），
    /// 即 <c>WebConfigurationAuthentication.GetIdentityId</c> 中的同两条路径。刻意<b>不采用</b>
    /// <c>RequestAuthenticator</c>：它在未登录时会按请求 IP 以「缺省身份」真的建出带标识的会话，
    /// 那样等于把「免登录环境」整体放开成「免密授权」。
    /// </para>
    /// <para>
    /// 仅按用户登录（无登录账号）、API 密钥、SSO 等方式建立的会话 <c>LoginableId</c> 为空，而授权码
    /// 只绑定登录账号，故这类会话一律按未登录处理，回落到登录名/密码页。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="loginName">登录名（确认页展示用）。</param>
    /// <returns>存在可用于授权的会话时返回 true。</returns>
    private bool TryGetSignedInUser(IRunningContext runningContext, out Comb loginableId, out string loginName)
    {
        loginableId = Comb.Empty;
        loginName = null;

        Comb identityId;
        if (!TryReadSessionId(runningContext, out identityId))
        {
            return false;
        }

        Identity identity;
        try
        {
            if (!runningContext.Service<IIdentityService>().TryGet(runningContext, identityId, out identity))
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            // 会话标识不存在时，IIdentityService 还原身份的过程中会抛异常：查不到会话记录会走“空数据”
            // 分支，而空会话的 ClientKey 为空，ClientManager.Get 直接抛 KeyNotFoundException。
            // 伪造、已过期清理或被顶号的历史标识都会走到这里，一律按未登录处理——
            // 授权端点不能因为一个不存在的会话标识就 500。
            Logger.Warn($"OAuth 授权解析平台会话失败，按未登录处理。IdentityId={identityId}", ex);
            return false;
        }

        // 会话标识与登录账号都非空才算“用登录账号登录”的会话。
        // 不要用 Identity.IsAuthenticated 判定：Identity 的构造路径上它恒为 true。
        if (identity.Id.IsEmpty || identity.LoginableId.IsEmpty)
        {
            return false;
        }

        // 登录账号必须仍在：授权码只绑定登录账号，账号已删除的会话不能用于授权。
        try
        {
            string name;
            if (!BentitySpec.Get<LoginableBentitySpec>(runningContext).TryGet(runningContext, identity.LoginableId, out name))
            {
                return false;
            }

            loginName = name;
        }
        catch (Exception ex)
        {
            Logger.Warn($"OAuth 授权解析登录账号失败，按未登录处理。IdentityId={identityId}, LoginableId={identity.LoginableId}", ex);
            return false;
        }

        // 登录账号表里登录名为空时退回会话上的登录名与登录账号标识，避免确认页显示空。
        // 注意由缓存还原的 Identity（IdentityCache.ToIdentity）不带登录名。
        if (string.IsNullOrEmpty(loginName))
        {
            loginName = string.IsNullOrEmpty(identity.LoginName) ? identity.LoginableId.ToString() : identity.LoginName;
        }

        loginableId = identity.LoginableId;
        return true;
    }

    /// <summary>
    /// 从请求中读取会话标识（URL 查询参数优先，其次 Cookie），名字取平台认证配置。
    /// <para>
    /// 刻意<b>不</b>读表单字段：会话标识只应由浏览器随请求头/URL 自动携带，接受表单提交的
    /// <c>ea_session</c> 会让构造出来的 POST 表单也能声明“我是某某会话”，没有必要开这个口子。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="identityId">会话标识。</param>
    /// <returns>读到非空会话标识时返回 true。</returns>
    private bool TryReadSessionId(IRunningContext runningContext, out Comb identityId)
    {
        identityId = Comb.Empty;

        WebConfigurationAuthentication authentication = WebConfiguration.GetCurrent(runningContext.Kernel).Authentication;

        string text = Request.Query[authentication.IdentityQueryStringName];
        if (!string.IsNullOrEmpty(text) && Plain.TryDeserialize(text, out identityId) && !identityId.IsEmpty)
        {
            return true;
        }

        identityId = Comb.Empty;

        string cookie = Request.Cookies[authentication.IdentityCookieName];
        if (string.IsNullOrEmpty(cookie))
        {
            return false;
        }

        try
        {
            identityId = Plain.DeserializeComb(cookie);
        }
        catch (Exception ex)
        {
            // Cookie 被改写或截断：按未登录处理，不把异常抛给客户端。
            Logger.Warn($"OAuth 授权读取平台会话 Cookie 失败，按未登录处理。IdentityCookieName={authentication.IdentityCookieName}", ex);
            identityId = Comb.Empty;
        }

        return !identityId.IsEmpty;
    }

    /// <summary>
    /// 渲染授权<b>确认</b>页：请求已带有效平台会话时，展示当前身份与授权对象，由用户点一次完成授权。
    /// <para>
    /// 与密码页同为自包含页面（内联样式、无脚本）。表单只提交隐藏的协议参数与按钮上的
    /// <c>use_session</c> 标记，<b>不</b>提交任何身份值——身份在服务端重新解析（见
    /// <see cref="SubmitAuthorizeWithSession"/>）。
    /// </para>
    /// </summary>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="clientName">客户端名称。</param>
    /// <param name="redirectUri">重定向地址。</param>
    /// <param name="codeChallenge">PKCE 的 code_challenge。</param>
    /// <param name="scope">授权范围。</param>
    /// <param name="state">客户端状态值。</param>
    /// <param name="loginName">当前登录名。</param>
    private async Task WriteAuthorizationConfirmPage(string clientId, string clientName, string redirectUri,
        string codeChallenge, string scope, string state, string loginName)
    {
        string action = Oauth21WebUtility.GetBaseUrl(Request) + Oauth21WebConstant.AuthorizePath;

        StringBuilder html = new StringBuilder();
        html.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\" />");
        html.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        html.Append("<title>授权确认</title><style>");
        html.Append("body{font-family:system-ui,Segoe UI,Arial,sans-serif;background:#f5f6f8;margin:0;padding:40px}");
        html.Append(".card{max-width:380px;margin:0 auto;background:#fff;border-radius:8px;padding:28px;box-shadow:0 2px 12px rgba(0,0,0,.08)}");
        html.Append("h1{font-size:18px;margin:0 0 18px}dl{margin:0;font-size:13px}");
        html.Append("dt{color:#888;margin:12px 0 2px}dd{margin:0;color:#222;word-break:break-all}");
        html.Append("button{width:100%;margin-top:20px;padding:10px;border:0;border-radius:4px;font-size:15px;cursor:pointer}");
        html.Append(".primary{background:#2f6fed;color:#fff}");
        html.Append(".secondary{background:#fff;color:#2f6fed;border:1px solid #c7d6f5}");
        html.Append("</style></head><body><div class=\"card\"><h1>授权访问本 MCP</h1>");
        html.Append("<dl><dt>当前登录</dt><dd>").Append(EscapeHtml(loginName)).Append("</dd>");
        html.Append("<dt>授权对象</dt><dd>").Append(EscapeHtml(string.IsNullOrEmpty(clientName) ? clientId : clientName)).Append("</dd>");
        html.Append("<dt>回调地址</dt><dd>").Append(EscapeHtml(GetRedirectDisplay(redirectUri))).Append("</dd></dl>");

        html.Append("<form id=\"oauth21-authorize-form\" method=\"post\" action=\"").Append(EscapeHtml(action)).Append("\">");
        AppendHidden(html, "client_id", clientId);
        AppendHidden(html, "redirect_uri", redirectUri);
        AppendHidden(html, "response_type", "code");
        AppendHidden(html, "code_challenge", codeChallenge);
        AppendHidden(html, "code_challenge_method", Oauth21WebConstant.CodeChallengeMethodS256);
        AppendHidden(html, "scope", scope);
        AppendHidden(html, "state", state);

        // 免密标记只来自被点击的按钮：不要再加同名的隐藏字段，否则表单里该参数会有两个值、
        // 「用其它账号登录」将读不到 0。
        html.Append("<button type=\"submit\" class=\"primary\" name=\"")
            .Append(Oauth21WebConstant.UseSessionParameterName).Append("\" value=\"1\">以当前身份继续授权</button>");
        html.Append("<button type=\"submit\" class=\"secondary\" name=\"")
            .Append(Oauth21WebConstant.UseSessionParameterName).Append("\" value=\"0\">用其它账号登录</button>");
        html.Append("</form><p style=\"font-size:12px;color:#888;margin-top:16px\">授权仅用于本客户端的 MCP 访问。</p>");
        html.Append("</div></body></html>");

        await Oauth21WebUtility.WriteHtmlAsync(Response, html.ToString()).ConfigureAwait(false);
    }

    /// <summary>
    /// 取回调地址在确认页上的展示文本：能解析出主机时只显示「架构://主机」，自定义协议只显示协议名。
    /// </summary>
    /// <param name="redirectUri">回调地址。</param>
    /// <returns>展示文本；无法解析时返回原文。</returns>
    private static string GetRedirectDisplay(string redirectUri)
    {
        Uri uri;
        if (string.IsNullOrEmpty(redirectUri) || !Uri.TryCreate(redirectUri, UriKind.Absolute, out uri))
        {
            return redirectUri;
        }

        return string.IsNullOrEmpty(uri.Host) ? uri.Scheme + ":" : uri.Scheme + "://" + uri.Host;
    }

    /// <summary>
    /// 按 RFC 6749 第 4.1.2.1 节带错误参数重定向回客户端。
    /// </summary>
    /// <param name="redirectUri">重定向地址。</param>
    /// <param name="state">客户端状态值。</param>
    /// <param name="error">错误码。</param>
    /// <param name="description">错误说明。</param>
    private async Task WriteAuthorizeError(string redirectUri, string state, string error, string description)
    {
        if (string.IsNullOrEmpty(redirectUri))
        {
            await Oauth21WebUtility.WriteErrorAsync(Response, 400, error, description).ConfigureAwait(false);
            return;
        }

        StringBuilder url = new StringBuilder(redirectUri);
        url.Append(redirectUri.IndexOf('?') >= 0 ? '&' : '?');
        url.Append("error=").Append(Uri.EscapeDataString(error));
        if (!string.IsNullOrEmpty(description))
        {
            url.Append("&error_description=").Append(Uri.EscapeDataString(description));
        }

        if (!string.IsNullOrEmpty(state))
        {
            url.Append("&state=").Append(Uri.EscapeDataString(state));
        }

        Response.Redirect(url.ToString());
    }

    /// <summary>
    /// 渲染授权<b>登录</b>页（授权成功后的呈现见 <see cref="WriteAuthorizationSuccessPage"/>，
    /// 已带平台会话时呈现的是 <see cref="WriteAuthorizationConfirmPage"/>）。
    /// <para>
    /// 本页用于未登录、会话不可用（登录账号缺失或已失效）以及用户在确认页选择「用其它账号登录」的情形。
    /// </para>
    /// <para>
    /// 页面自包含（不依赖站点前端资源），只含内联样式、不含脚本：密码以明文经 HTTPS 提交，
    /// 由服务端按平台口径预处理后做一次性校验，验证后立即丢弃——明文不落库，也不需要往页面注入
    /// 预处理盐或内联哈希实现。
    /// </para>
    /// </summary>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="redirectUri">重定向地址。</param>
    /// <param name="codeChallenge">PKCE 的 code_challenge。</param>
    /// <param name="scope">授权范围。</param>
    /// <param name="state">客户端状态值。</param>
    /// <param name="errorMessage">错误提示。</param>
    private async Task WriteAuthorizationPage(string clientId, string redirectUri, string codeChallenge,
        string scope, string state, string errorMessage)
    {
        string action = Oauth21WebUtility.GetBaseUrl(Request) + Oauth21WebConstant.AuthorizePath;

        StringBuilder html = new StringBuilder();
        html.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\" />");
        html.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        html.Append("<title>授权登录</title><style>");
        html.Append("body{font-family:system-ui,Segoe UI,Arial,sans-serif;background:#f5f6f8;margin:0;padding:40px}");
        html.Append(".card{max-width:380px;margin:0 auto;background:#fff;border-radius:8px;padding:28px;box-shadow:0 2px 12px rgba(0,0,0,.08)}");
        html.Append("h1{font-size:18px;margin:0 0 18px}label{display:block;font-size:13px;color:#555;margin:12px 0 4px}");
        html.Append("input[type=text],input[type=password]{width:100%;box-sizing:border-box;padding:9px 10px;border:1px solid #d0d3d9;border-radius:4px;font-size:14px}");
        html.Append("button{width:100%;margin-top:20px;padding:10px;border:0;border-radius:4px;background:#2f6fed;color:#fff;font-size:15px;cursor:pointer}");
        html.Append(".error{background:#fdecec;color:#b3261e;border-radius:4px;padding:9px 10px;font-size:13px;margin-bottom:6px}");
        html.Append("</style></head><body><div class=\"card\"><h1>授权访问本 MCP</h1>");

        if (!string.IsNullOrEmpty(errorMessage))
        {
            html.Append("<div class=\"error\">").Append(EscapeHtml(errorMessage)).Append("</div>");
        }

        html.Append("<form id=\"oauth21-authorize-form\" method=\"post\" action=\"").Append(EscapeHtml(action)).Append("\">");
        AppendHidden(html, "client_id", clientId);
        AppendHidden(html, "redirect_uri", redirectUri);
        AppendHidden(html, "response_type", "code");
        AppendHidden(html, "code_challenge", codeChallenge);
        AppendHidden(html, "code_challenge_method", Oauth21WebConstant.CodeChallengeMethodS256);
        AppendHidden(html, "scope", scope);
        AppendHidden(html, "state", state);

        html.Append("<label for=\"login_name\">登录名</label>");
        html.Append("<input type=\"text\" id=\"login_name\" name=\"login_name\" autocomplete=\"username\" autofocus />");
        html.Append("<label for=\"password\">密码</label>");
        html.Append("<input type=\"password\" id=\"password\" name=\"password\" autocomplete=\"current-password\" />");
        html.Append("<button type=\"submit\">登录并授权</button>");
        html.Append("</form><p style=\"font-size:12px;color:#888;margin-top:16px\">密码仅用于本次验证，验证后立即丢弃。</p>");
        html.Append("</div></body></html>");

        await Oauth21WebUtility.WriteHtmlAsync(Response, html.ToString()).ConfigureAwait(false);
    }

    /// <summary>
    /// 追加隐藏表单字段（值为空时跳过）。
    /// </summary>
    /// <param name="html">目标缓冲区。</param>
    /// <param name="name">字段名。</param>
    /// <param name="value">字段值。</param>
    private static void AppendHidden(StringBuilder html, string name, string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        html.Append("<input type=\"hidden\" name=\"").Append(EscapeHtml(name))
            .Append("\" value=\"").Append(EscapeHtml(value)).Append("\" />");
    }

    /// <summary>
    /// HTML 转义。
    /// </summary>
    /// <param name="value">文本。</param>
    /// <returns>转义后的文本。</returns>
    private static string EscapeHtml(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
    }

    #endregion

    #region 门禁与配置

    /// <summary>
    /// 端点门禁：未启用时写 404 并返回 false。
    /// </summary>
    /// <returns>可以继续处理时返回 true。</returns>
    private async Task<bool> EnterRequestAsync()
    {
        if (enabled)
        {
            return true;
        }

        await Oauth21WebUtility.WriteErrorAsync(Response, 404, Oauth21Error.InvalidRequest, "OAuth 2.1 端点未启用。").ConfigureAwait(false);
        return false;
    }

    /// <summary>
    /// 读取以秒为单位的有效期配置；缺失或非法时用缺省值。
    /// </summary>
    /// <param name="section">配置节。</param>
    /// <param name="key">配置键。</param>
    /// <param name="defaultValue">缺省值。</param>
    /// <returns>有效期。</returns>
    private static TimeSpan ReadLifetime(IConfigurationSection section, string key, TimeSpan defaultValue)
    {
        double seconds;
        if (double.TryParse(section[key], NumberStyles.Float, CultureInfo.InvariantCulture, out seconds) && seconds > 0)
        {
            return TimeSpan.FromSeconds(seconds);
        }

        return defaultValue;
    }

    #endregion

    #region 请求解析

    /// <summary>
    /// 读取单值请求参数。
    /// </summary>
    /// <param name="name">参数名。</param>
    /// <returns>参数值。</returns>
    private string ReadParameter(string name)
    {
        return Oauth21WebUtility.ReadParameter(Request, name);
    }

    /// <summary>
    /// 组装令牌端点请求。
    /// </summary>
    /// <param name="grantType">授权类型。</param>
    /// <returns>令牌请求。</returns>
    private Oauth21TokenRequest ReadTokenRequest(string grantType)
    {
        return new Oauth21TokenRequest
        {
            GrantType = grantType,
            ClientId = ReadParameter("client_id"),
            ClientSecret = ReadParameter("client_secret"),
            Code = ReadParameter("code"),
            CodeVerifier = ReadParameter("code_verifier"),
            RedirectUri = ReadParameter("redirect_uri"),
            RefreshToken = ReadParameter("refresh_token"),
            AccessTokenLifetime = accessTokenLifetime,
            RefreshTokenLifetime = refreshTokenLifetime,
            Ip = HttpContext.Connection.RemoteIpAddress == null
                ? null
                : HttpContext.Connection.RemoteIpAddress.ToString(),
            IsLocal = HttpContext.Connection.RemoteIpAddress == null
                ? false
                : System.Net.IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress),
        };
    }

    /// <summary>
    /// 读取并解析 RFC 7591 的客户端注册请求体。
    /// </summary>
    /// <returns>注册请求。</returns>
    private async Task<Oauth21ClientRegistrationRequest> ReadRegistrationRequestAsync()
    {
        string body = await ReadRequestBodyAsync().ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidRequest, "请求体不能为空。");
        }

        Oauth21ClientRegistrationRequest request = new Oauth21ClientRegistrationRequest
        {
            RedirectUris = new List<string>(),
            GrantTypes = new List<string>(),
        };

        using (JsonDocument document = JsonDocument.Parse(body))
        {
            JsonElement root = document.RootElement;
            request.ClientName = ReadJsonString(root, "client_name");
            request.Scope = ReadJsonString(root, "scope");
            ReadJsonStringArray(root, "redirect_uris", request.RedirectUris);
            ReadJsonStringArray(root, "grant_types", request.GrantTypes);
            request.GenerateSecret = !string.Equals(ReadJsonString(root, "token_endpoint_auth_method"), "none",
                StringComparison.OrdinalIgnoreCase);
        }

        if (request.GrantTypes.Count == 0)
        {
            request.GrantTypes.Add(Oauth21WebConstant.GrantTypeAuthorizationCode);
            request.GrantTypes.Add(Oauth21WebConstant.GrantTypeRefreshToken);
        }

        return request;
    }

    /// <summary>
    /// 读取请求体文本。
    /// </summary>
    /// <returns>请求体文本。</returns>
    private async Task<string> ReadRequestBodyAsync()
    {
        // 前面的中间件可能已消费过 InputStream，先复位到起点再整体读取。
        if (Request.Body.CanSeek)
        {
            Request.Body.Position = 0;
        }

        using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8, false, 1024, true))
        {
            return await reader.ReadToEndAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// 读取 JSON 字符串字段。
    /// </summary>
    /// <param name="root">根元素。</param>
    /// <param name="name">字段名。</param>
    /// <returns>字段值；不存在时返回 null。</returns>
    private static string ReadJsonString(JsonElement root, string name)
    {
        JsonElement value;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty(name, out value))
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }

    /// <summary>
    /// 读取 JSON 字符串数组字段。
    /// </summary>
    /// <param name="root">根元素。</param>
    /// <param name="name">字段名。</param>
    /// <param name="target">目标集合。</param>
    private static void ReadJsonStringArray(JsonElement root, string name, IList<string> target)
    {
        JsonElement value;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty(name, out value))
        {
            return;
        }

        if (value.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in value.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    string text = item.GetString();
                    if (!string.IsNullOrEmpty(text))
                    {
                        target.Add(text);
                    }
                }
            }

            return;
        }

        if (value.ValueKind == JsonValueKind.String)
        {
            string text = value.GetString();
            if (!string.IsNullOrEmpty(text))
            {
                target.Add(text);
            }
        }
    }

    #endregion
}
