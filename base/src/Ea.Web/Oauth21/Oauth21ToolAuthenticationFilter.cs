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
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using Ea.Authentication;
using Ea.Authentication.Configuration;
using Ea.Authorization;
using Ea.Mcp;
using Ea.Oauth21;
using AspNetCoreHttpContext = Microsoft.AspNetCore.Http.HttpContext;
using AspNetCoreHttpRequest = Microsoft.AspNetCore.Http.HttpRequest;

namespace Ea.Web.Oauth21;

/// <summary>
/// MCP 工具调用入口的令牌验证过滤器。
/// <para>
/// 职责：
/// <list type="number">
/// <item><description>解析 <c>Authorization: Bearer &lt;token&gt;</c>，按摘要查表校验不透明访问令牌；</description></item>
/// <item><description>由令牌取出平台会话标识（<c>IdentityId</c>），用会话服务还原平台身份；</description></item>
/// <item><description>还原平台身份并返回给调用方（同时写入请求级的 <c>HttpContext.User</c>），
/// 由调用方在自己的执行流里用 <see cref="Principal.SetCurrent"/> 注入；</description></item>
/// <item><description>未认证时（缺 Bearer、令牌无效、平台会话已失效）按请求 IP 尝试以<b>缺省身份</b>进入，
/// 处理方式参考 <c>RequestAuthenticator</c> 对缺省身份的处置（见 <see cref="TryCreateDefaultPrincipal"/>）。</description></item>
/// </list>
/// <b>两类 401 严格区分</b>：平台会话失效时，除返回 401 外还会<b>吊销该用户的全部 OAuth 令牌</b>，
/// 并带上 <c>error_description="erp_session_expired"</c>，避免 WorkBuddy 把平台登录失效误判为
/// OAuth 令牌失效；而 OAuth 令牌本身无效时只返回 401 <c>invalid_token</c>，<b>不做任何吊销</b>。
/// 命中缺省身份的请求不返回 401，也<b>不吊销令牌</b>。
/// </para>
/// <para>
/// 平台会话失效的判定依据是 <see cref="IIdentityService.TryGet"/> 返回 false——会话被强制登出、
/// 因会话冲突被替换或超时清理时都会如此。该分支是<b>一次性短路</b>：令牌已被吊销，客户端下次
/// 刷新会拿到 <c>invalid_grant</c> 并触发完整重新授权，不会无限重试。
/// </para>
/// </summary>
internal static class Oauth21ToolAuthenticationFilter
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 校验 Bearer 访问令牌并返回要注入的平台身份。
    /// </summary>
    /// <param name="context">ASP.NET Core 的 HTTP 上下文。</param>
    /// <param name="baseUrl">授权服务器基准地址（用于 <c>resource_metadata</c>）。</param>
    /// <returns>认证通过返回要注入的平台身份；否则已写出 401 响应并返回 null。</returns>
    /// <remarks>
    /// <para>
    /// 异步：响应体必须用异步写（Kestrel 默认 <c>AllowSynchronousIO=false</c>）。
    /// </para>
    /// <para>
    /// <b>身份由调用方注入</b>：<see cref="Principal.SetCurrent"/> 写入的是 <c>AsyncLocal</c>，
    /// 而 AsyncLocal 的写入只向<b>下游</b>传播——在被 await 的 async 方法内部设置后，
    /// 调用方在 await 返回时 ExecutionContext 会还原，因而读不到。故这里只返回身份，
    /// 由调用方在自己的执行流里调用 <see cref="Principal.SetCurrent"/>，其后的处理才读得到。
    /// </para>
    /// </remarks>
    internal static async Task<Principal> AuthenticateAsync(AspNetCoreHttpContext context, string baseUrl)
    {
        ArgumentValidation.CheckNull(nameof(context), context);

        IPAddress ipAddress = context.Connection.RemoteIpAddress;
        bool isLocal = ipAddress != null && IPAddress.IsLoopback(ipAddress);

        string token = GetBearerToken(context.Request);
        if (string.IsNullOrEmpty(token))
        {
            // 未认证（缺 Bearer 令牌）：先按请求 IP 尝试以缺省身份进入
            Principal defaultPrincipal = TryCreateDefaultPrincipal(context, ipAddress, isLocal);
            if (defaultPrincipal != null)
            {
                return defaultPrincipal;
            }

            await Oauth21WebUtility.WriteUnauthorizedAsync(context.Response, baseUrl, "invalid_token", "缺少 Bearer 访问令牌。").ConfigureAwait(false);
            return null;
        }

        // 1) 校验访问令牌（只读查询）。
        Oauth21TokenInfo info;
        using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(AuthenticateAsync)))
        {
            if (!runningContext.Service<IOauth21TokenService>().TryValidateAccessToken(runningContext, token, out info))
            {
                // OAuth 侧失效：先按请求 IP 尝试缺省身份；未命中才回 invalid_token，不动平台会话与令牌。
                Principal defaultPrincipal = TryCreateDefaultPrincipal(context, ipAddress, isLocal);
                if (defaultPrincipal != null)
                {
                    return defaultPrincipal;
                }

                await Oauth21WebUtility.WriteUnauthorizedAsync(context.Response, baseUrl, "invalid_token", "访问令牌无效、已过期或已吊销。").ConfigureAwait(false);
                return null;
            }
        }

        // 2) 由平台会话标识还原身份（注入交给调用方）。
        Principal principal = null;
        if (!info.IdentityId.IsEmpty)
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(AuthenticateAsync)))
            {
                Identity identity;
                if (runningContext.Service<IIdentityService>().TryGet(runningContext, info.IdentityId, out identity))
                {
                    identity.Ip = ipAddress;
                    identity.IsLocal = isLocal;

                    principal = PrincipalUtil.Create(runningContext, identity);

                    // 请求级身份（ASP.NET 语义），与 AsyncLocal 的线程上下文无关，可跨 await 保留。
                    context.User = principal;
                }
            }
        }

        if (principal != null)
        {
            return principal;
        }

        // 3) 平台会话已失效（或令牌未绑定会话）：先按请求 IP 尝试缺省身份，命中即按缺省身份进入，
        //    不再吊销令牌（避免把仍可用的令牌误吊销）。
        Principal ghostPrincipal = TryCreateDefaultPrincipal(context, ipAddress, isLocal);
        if (ghostPrincipal != null)
        {
            return ghostPrincipal;
        }

        // 4) 仍未认证：吊销该用户的全部 OAuth 令牌，使后续 refresh_token 拿到 invalid_grant，
        //    从而触发完整重新授权（一次性短路，避免客户端无限重试）。
        if (!info.LoginableId.IsEmpty)
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(AuthenticateAsync)))
            {
                runningContext.Service<IOauth21TokenService>()
                    .RevokeTokensOfUser(runningContext, info.LoginableId, "平台会话已失效");
            }
        }

        await Oauth21WebUtility.WriteUnauthorizedAsync(
            context.Response, baseUrl, "invalid_token", "平台会话已失效，请重新登录平台后再授权。",
            Oauth21WebConstant.PlatformSessionExpired).ConfigureAwait(false);
        return null;
    }

    /// <summary>
    /// 未认证时按请求 IP 尝试以缺省身份「幽灵身份」进入（处置方式参考 <c>RequestAuthenticator</c> 的缺省身份）。
    /// <para>
    /// <b>幽灵身份</b>：只按缺省身份配置的登录账号组装身份，<b>不创建、也不复用平台会话</b>——
    /// 不写库、不产生会话标识，仅本次请求有效（逐请求按请求 IP 判定），因此不会与真实会话互相踢出；
    /// 客户端固定取 <see cref="McpClient"/>，与 MCP 授权建立的会话保持同一客户端键口径。
    /// </para>
    /// <para>
    /// 未启用缺省身份、IP 未命中、登录账号不存在、内核处于非正常状态或取配置出错时一律返回 null，
    /// 由调用方继续原有的 401 流程（与内核异常时不做缺省身份的保守策略一致）。
    /// </para>
    /// </summary>
    /// <param name="context">ASP.NET Core 的 HTTP 上下文。</param>
    /// <param name="ipAddress">客户端 IP；为空时不尝试。</param>
    /// <param name="isLocal">是否本机。</param>
    /// <returns>命中缺省身份时返回要注入的平台身份（同时写入请求级 <c>HttpContext.User</c>）；否则返回 null。</returns>
    private static Principal TryCreateDefaultPrincipal(AspNetCoreHttpContext context, IPAddress ipAddress, bool isLocal)
    {
        if (ipAddress == null)
        {
            return null;
        }

        try
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(TryCreateDefaultPrincipal)))
            {
                // 内核处于非正常状态时不做缺省身份（身份依赖角色/权限等元数据，此时不可靠）
                if (runningContext.Kernel.Status != KernelStatus.Normal)
                {
                    return null;
                }

                DefaultPrincipals defaultPrincipals = AuthenticationConfiguration.GetCurrent(runningContext.Kernel).DefaultPrincipals;
                IClient client = ClientManager.GetInstance(runningContext.Kernel).Get<McpClient>();

                Identity identity;
                if (!defaultPrincipals.TryCreateGhostIdentity(runningContext, client, ipAddress, isLocal, out identity))
                {
                    return null;
                }

                Principal principal = PrincipalUtil.Create(runningContext, identity);

                // 请求级身份（ASP.NET 语义），与 AsyncLocal 的线程上下文无关，可跨 await 保留。
                context.User = principal;

                // 审计：记录以哪个 IP 的请求获得了哪个缺省身份（无会话标识，即为幽灵身份）
                Logger.Info($"Default principal ghost identity created. Ip={ipAddress}, {identity.Inspect()}");

                return principal;
            }
        }
        catch (Exception ex)
        {
            // 取配置/建身份出错时降级为“不做缺省身份”，不影响原有的 401 流程
            Logger.Error("Create default principal ghost identity error.", ex);
            return null;
        }
    }

    /// <summary>
    /// 从 Authorization 头中取出 Bearer 令牌。
    /// </summary>
    /// <param name="request">HTTP 请求。</param>
    /// <returns>令牌明文；缺失或格式不符时返回 null。</returns>
    private static string GetBearerToken(AspNetCoreHttpRequest request)
    {
        if (request == null)
        {
            return null;
        }

        string authorization = request.Headers["Authorization"];
        if (string.IsNullOrEmpty(authorization))
        {
            return null;
        }

        const string prefix = "Bearer ";
        if (authorization.Length <= prefix.Length
            || !authorization.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return authorization.Substring(prefix.Length).Trim();
    }
}
