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
using System.Text;
using System.Text.Json;
using Ea.Authentication;
using Ea.Data;
using Ea.Data.Command;
using Ea.Expressive;
using Ea.Mcp;

namespace Ea.Oauth21;

/// <summary>
/// OAuth 2.1 令牌服务实现。
/// <para>
/// <b>安全约束（改动时请保持）：</b>
/// <list type="bullet">
/// <item><description>绝不存储用户密码：密码只在 <see cref="AuthenticateCredential"/> 内做一次性校验，随即丢弃；</description></item>
/// <item><description>所有令牌、授权码与客户端密钥只保存 SHA-256 摘要，明文仅在签发响应中出现一次；</description></item>
/// <item><description>刷新令牌每次刷新都轮换，旧令牌立即吊销；已吊销/已轮换的令牌一律 invalid_grant；</description></item>
/// <item><description>PKCE 强制 S256，比较使用固定时间比较。</description></item>
/// </list>
/// <b>授权端点不写库</b>：<see cref="AuthenticateCredential"/> 只校验不落痕，平台会话与令牌一律在
/// <see cref="RedeemAuthorizationCode"/> 内创建——避免一次授权登录留下无从引用的孤儿记录。
/// </para>
/// </summary>
[Service(typeof(IOauth21TokenService), typeof(IBentityService), typeof(IBentitySpecService))]
internal sealed class Oauth21TokenService : AbstractService, IOauth21TokenService
{
    /// <summary>
    /// 访问令牌默认有效期（1 小时）。
    /// </summary>
    private static readonly TimeSpan DefaultAccessTokenLifetime = TimeSpan.FromHours(1);

    /// <summary>
    /// 刷新令牌默认有效期（30 天）。
    /// </summary>
    private static readonly TimeSpan DefaultRefreshTokenLifetime = TimeSpan.FromDays(30);

    /// <summary>
    /// 授权码默认有效期（60 秒）。
    /// </summary>
    private static readonly TimeSpan DefaultAuthorizationCodeLifetime = TimeSpan.FromSeconds(60);

    private Oauth21ClientBentitySpec clientSpec;
    private Oauth21AuthorizationCodeBentitySpec authorizationCodeSpec;
    private Oauth21AccessTokenBentitySpec accessTokenSpec;
    private Oauth21RefreshTokenBentitySpec refreshTokenSpec;
    private LoginableBentitySpec loginableSpec;

    #region 一次性凭据校验

    /// <summary>
    /// 校验登录名与密码（一次性，密码随即丢弃），返回登录账号标识；不写入任何数据。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">登录凭据。</param>
    /// <returns>登录账号标识。</returns>
    public Comb AuthenticateCredential(IRunningContext runningContext, Oauth21CredentialRequest request)
    {
        ArgumentValidation.CheckNull(nameof(request), request);

        if (string.IsNullOrEmpty(request.LoginName))
        {
            throw new Oauth21Exception(Oauth21Error.AccessDenied, "请输入登录名。");
        }

        // 明文仅存在于本次调用内，验证后立即丢弃，任何实体都不保存。
        // 库中存放的是 EncryptPretreated(Pretreat(明文), 记录盐)（见 AbstractPasswordEncryptionTrigger
        // 与 LoginableBentitySpec 的密码写入逻辑）。平台登录页由前端（Ea.Web.Authentication.Login.js
        // 的 PasswordInput.collect）先算一次 MD5(明文 + pretreatSalt) 再提交，那一步与
        // PasswordBfield.Pretreat 等价、属于【同一层】；本页提交的是明文，所以服务端补这一次
        // Pretreat 即与库中口径对齐，不应再叠加第二层。
        string pretreatedPassword = loginableSpec.PasswordBfield.Pretreat(runningContext, request.Password);

        IPrimaryCredential credential = new LoginNamePasswordCredential
        {
            LoginName = request.LoginName,
            PretreatedPassword = pretreatedPassword,
            ClientKey = ClientManager.GetInstance(runningContext.Kernel).Get<McpClient>().Key,
        };

        AuthenticatingResult result = credential.Authenticate(runningContext);
        if (result.Failure)
        {
            try
            {
                Ea.Log.GetLogger(typeof(Oauth21TokenService)).Audit(Ea.Logging.AuditEntry.ForEvent(
                    Ea.Logging.AuditCategory.Login, Ea.Logging.AuditAction.Login, Ea.Logging.AuditResult.Failure,
                    Ea.Logging.AuditClient.OAuth, "OAuth21", 0,
                    $"LoginName={request.LoginName}; LoginableId={result.LoginableId}; Reason={result.Reason}",
                    "Session", result.LoginableId.ToString()));
            }
            catch
            {
                // 审核日志写入失败不影响认证
            }

            throw new Oauth21Exception(Oauth21Error.AccessDenied, result.Reason);
        }

        return result.LoginableId;
    }

    #endregion

    #region 平台会话

    /// <summary>
    /// 确保 <see cref="McpClient"/> 名下的平台会话存在，并返回该会话。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="ip">客户端 IP。</param>
    /// <param name="isLocal">是否本机。</param>
    /// <returns>平台会话。</returns>
    public Identity EnsureMcpSession(IRunningContext runningContext, Comb loginableId, string ip, bool isLocal)
    {
        ArgumentValidation.CheckEmpty(nameof(loginableId), loginableId);

        IClient client = ClientManager.GetInstance(runningContext.Kernel).Get<McpClient>();
        IPAddress ipAddress;
        if (!IPAddress.TryParse(ip, out ipAddress))
        {
            ipAddress = IPAddress.None;
        }

        // forceNew=false：复用同（登录账号、用户、McpClient、空补充键）的既有会话，重复授权不会堆积会话。
        // 客户端键为 "Mcp"，与浏览器会话（PcBrowserClient）不同，两者互不踢出。
        return runningContext.Service<IIdentityService>()
            .Login(runningContext, loginableId, client, string.Empty, true, false, ipAddress, isLocal);
    }

    #endregion

    #region 客户端（RFC 7591）

    /// <summary>
    /// 动态注册一个客户端；客户端密钥只在本次返回中出现，库中只保存摘要。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">注册请求。</param>
    /// <returns>注册结果。</returns>
    public Oauth21ClientRegistration RegisterClient(IRunningContext runningContext, Oauth21ClientRegistrationRequest request)
    {
        ArgumentValidation.CheckNull(nameof(request), request);

        if (request.RedirectUris == null || request.RedirectUris.Count == 0)
        {
            throw new Oauth21Exception(Oauth21Error.InvalidRequest, "redirect_uris 不能为空。");
        }

        string clientId = Oauth21TokenGenerator.CreateToken();
        string clientSecret = request.GenerateSecret ? Oauth21TokenGenerator.CreateToken() : null;
        DateTimeOffset now = runningContext.StartingTime;

        Edata data = clientSpec.Bentity.CreateNew(runningContext, Comb.NewComb());
        data[clientSpec.ClientIdBfield.EntityFieldName] = clientId;
        data[clientSpec.ClientSecretHashBfield.EntityFieldName] = clientSecret == null
            ? string.Empty
            : Oauth21TokenGenerator.ComputeHash(clientSecret);
        data[clientSpec.ClientNameBfield.EntityFieldName] = request.ClientName ?? string.Empty;
        data[clientSpec.RedirectUrisBfield.EntityFieldName] = JoinLines(request.RedirectUris);
        data[clientSpec.GrantTypesBfield.EntityFieldName] = JoinLines(request.GrantTypes);
        data[clientSpec.ScopeBfield.EntityFieldName] = request.Scope ?? string.Empty;
        data[clientSpec.CreatedAtBfield.EntityFieldName] = now;
        data[clientSpec.DisabledBfield.EntityFieldName] = false;
        EdataAddCommand.Execute(runningContext, data);

        return new Oauth21ClientRegistration
        {
            ClientId = clientId,
            ClientSecret = clientSecret,
            ClientName = request.ClientName,
            CreatedAt = now,
        };
    }

    /// <summary>
    /// 按客户端标识查找已注册且未停用的客户端。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="client">客户端信息。</param>
    /// <returns>找到时返回 true。</returns>
    public bool TryGetClient(IRunningContext runningContext, string clientId, out Oauth21ClientInfo client)
    {
        client = null;
        if (string.IsNullOrEmpty(clientId))
        {
            return false;
        }

        Edata data = runningContext.Actuator<IDao>()
            .CreateCriteria(clientSpec.EntityName).SetDefaultIncludeLong(true)
            .Add(VariableExpression.Eq(clientSpec.ClientIdBfield.EntityFieldName, clientId))
            .UniqueResult();

        if (data == null || data.GetBoolean(clientSpec.DisabledBfield.EntityFieldName))
        {
            return false;
        }

        client = new Oauth21ClientInfo
        {
            ClientId = data.GetString(clientSpec.ClientIdBfield.EntityFieldName),
            ClientSecretHash = data.GetString(clientSpec.ClientSecretHashBfield.EntityFieldName),
            ClientName = data.GetString(clientSpec.ClientNameBfield.EntityFieldName),
            RedirectUris = SplitLines(data.GetString(clientSpec.RedirectUrisBfield.EntityFieldName)),
            GrantTypes = SplitLines(data.GetString(clientSpec.GrantTypesBfield.EntityFieldName)),
            Scope = data.GetString(clientSpec.ScopeBfield.EntityFieldName),
        };
        return true;
    }

    #endregion

    #region 授权码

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
    public string IssueAuthorizationCode(IRunningContext runningContext, string clientId, Comb loginableId,
        string redirectUri, string codeChallenge, string scope, TimeSpan lifetime)
    {
        ArgumentValidation.CheckEmpty(nameof(loginableId), loginableId);

        string code = Oauth21TokenGenerator.CreateToken();
        DateTimeOffset now = runningContext.StartingTime;
        TimeSpan effectiveLifetime = lifetime > TimeSpan.Zero ? lifetime : DefaultAuthorizationCodeLifetime;

        Edata data = authorizationCodeSpec.Bentity.CreateNew(runningContext, Comb.NewComb());
        data[authorizationCodeSpec.CodeHashBfield.EntityFieldName] = Oauth21TokenGenerator.ComputeHash(code);
        data[authorizationCodeSpec.ClientIdBfield.EntityFieldName] = clientId ?? string.Empty;
        data.SetDataKey(authorizationCodeSpec.LoginableBfield.EntitySicite, CreateLoginableKey(loginableId));
        data[authorizationCodeSpec.RedirectUriBfield.EntityFieldName] = redirectUri ?? string.Empty;
        data[authorizationCodeSpec.CodeChallengeBfield.EntityFieldName] = codeChallenge ?? string.Empty;
        data[authorizationCodeSpec.ScopeBfield.EntityFieldName] = scope ?? string.Empty;
        data[authorizationCodeSpec.CreatedAtBfield.EntityFieldName] = now;
        data[authorizationCodeSpec.ExpiresAtBfield.EntityFieldName] = now.Add(effectiveLifetime);
        data[authorizationCodeSpec.UsedBfield.EntityFieldName] = false;
        EdataAddCommand.Execute(runningContext, data);

        return code;
    }

    #endregion

    #region 令牌

    /// <summary>
    /// 用授权码换取令牌对（校验 PKCE S256，授权码一次性作废），并确保平台会话存在。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">令牌请求。</param>
    /// <returns>令牌对。</returns>
    public Oauth21TokenPair RedeemAuthorizationCode(IRunningContext runningContext, Oauth21TokenRequest request)
    {
        ArgumentValidation.CheckNull(nameof(request), request);

        Oauth21ClientInfo client = RequiredClient(runningContext, request);

        Edata codeData = runningContext.Actuator<IDao>()
            .CreateCriteria(authorizationCodeSpec.EntityName).SetDefaultIncludeLong(true)
            .Add(VariableExpression.Eq(authorizationCodeSpec.CodeHashBfield.EntityFieldName,
                Oauth21TokenGenerator.ComputeHash(request.Code ?? string.Empty)))
            .UniqueResult();

        if (codeData == null)
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "授权码无效。");
        }

        if (codeData.GetBoolean(authorizationCodeSpec.UsedBfield.EntityFieldName))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "授权码已被使用。");
        }

        if (codeData.GetDateTimeOffset(authorizationCodeSpec.ExpiresAtBfield.EntityFieldName) <= runningContext.StartingTime)
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "授权码已过期。");
        }

        if (!string.Equals(codeData.GetString(authorizationCodeSpec.ClientIdBfield.EntityFieldName),
                request.ClientId, StringComparison.Ordinal))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "授权码与客户端不匹配。");
        }

        if (!string.Equals(codeData.GetString(authorizationCodeSpec.RedirectUriBfield.EntityFieldName),
                request.RedirectUri ?? string.Empty, StringComparison.Ordinal))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "redirect_uri 与授权时不一致。");
        }

        // 强制 PKCE S256：用固定时间比较，避免时序泄露。
        string expectedChallenge = codeData.GetString(authorizationCodeSpec.CodeChallengeBfield.EntityFieldName);
        if (string.IsNullOrEmpty(request.CodeVerifier)
            || !Oauth21TokenGenerator.FixedTimeEquals(
                Oauth21TokenGenerator.ComputeCodeChallenge(request.CodeVerifier), expectedChallenge))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "PKCE code_verifier 校验失败。");
        }

        // 授权码一次性作废：先作废再签发，重放同一授权码必然拿到 invalid_grant。
        codeData[authorizationCodeSpec.UsedBfield.EntityFieldName] = true;
        EdataModifyCommand.Execute(runningContext, codeData);

        Comb loginableId = codeData.GetDataKey(authorizationCodeSpec.LoginableBfield.EntitySicite).Id;
        string scope = codeData.GetString(authorizationCodeSpec.ScopeBfield.EntityFieldName);

        // 只有在这里（而不是授权端点）才创建平台会话。
        Identity identity = EnsureMcpSession(runningContext, loginableId, request.Ip, request.IsLocal);

        return IssueTokenPair(runningContext, request, client.ClientId, loginableId, identity.Id, scope, Comb.Empty);
    }

    /// <summary>
    /// 用刷新令牌换取新的令牌对，并轮换刷新令牌（旧令牌立即吊销）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">令牌请求。</param>
    /// <returns>令牌对。</returns>
    public Oauth21TokenPair RefreshToken(IRunningContext runningContext, Oauth21TokenRequest request)
    {
        ArgumentValidation.CheckNull(nameof(request), request);

        Oauth21ClientInfo client = RequiredClient(runningContext, request);

        Edata refreshData = runningContext.Actuator<IDao>()
            .CreateCriteria(refreshTokenSpec.EntityName).SetDefaultIncludeLong(true)
            .Add(VariableExpression.Eq(refreshTokenSpec.TokenHashBfield.EntityFieldName,
                Oauth21TokenGenerator.ComputeHash(request.RefreshToken ?? string.Empty)))
            .UniqueResult();

        // 不存在、已吊销（含已轮换）或已过期：一律 invalid_grant，促使客户端触发完整重新授权。
        if (refreshData == null
            || refreshData.GetBoolean(refreshTokenSpec.RevokedBfield.EntityFieldName)
            || refreshData.GetDateTimeOffset(refreshTokenSpec.ExpiresAtBfield.EntityFieldName) <= runningContext.StartingTime)
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "刷新令牌无效、已过期或已吊销。");
        }

        if (!string.Equals(refreshData.GetString(refreshTokenSpec.ClientIdBfield.EntityFieldName),
                request.ClientId, StringComparison.Ordinal))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "刷新令牌与客户端不匹配。");
        }

        Comb loginableId = refreshData.GetDataKey(refreshTokenSpec.LoginableBfield.EntitySicite).Id;
        Comb identityId = refreshData.GetComb(refreshTokenSpec.IdentityIdBfield.EntityFieldName);
        string scope = refreshData.GetString(refreshTokenSpec.ScopeBfield.EntityFieldName);

        // 平台会话若已失效，禁止继续刷新，并整批吊销该用户的 OAuth 令牌（一次性短路，避免客户端无限重试）。
        if (identityId.IsEmpty
            || !runningContext.Service<IIdentityService>().TryGet(runningContext, identityId, out _))
        {
            RevokeTokensOfUser(runningContext, loginableId, "平台会话已失效");
            throw new Oauth21Exception(Oauth21Error.InvalidGrant, "平台会话已失效，请重新授权。");
        }

        // 轮换：旧刷新令牌立即吊销，并记下轮换来源。
        Comb rotatedFromId = refreshData.Id;
        refreshData[refreshTokenSpec.RevokedBfield.EntityFieldName] = true;
        refreshData[refreshTokenSpec.RevokedReasonBfield.EntityFieldName] = "刷新轮换";
        EdataModifyCommand.Execute(runningContext, refreshData);

        return IssueTokenPair(runningContext, request, client.ClientId, loginableId, identityId, scope, rotatedFromId);
    }

    /// <summary>
    /// 校验访问令牌，并解析出关联的平台会话标识。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="accessToken">访问令牌明文。</param>
    /// <param name="info">解析结果。</param>
    /// <returns>访问令牌有效时返回 true。</returns>
    public bool TryValidateAccessToken(IRunningContext runningContext, string accessToken, out Oauth21TokenInfo info)
    {
        info = null;
        if (string.IsNullOrEmpty(accessToken))
        {
            return false;
        }

        Edata data = runningContext.Actuator<IDao>()
            .CreateCriteria(accessTokenSpec.EntityName).SetDefaultIncludeLong(true)
            .Add(VariableExpression.Eq(accessTokenSpec.TokenHashBfield.EntityFieldName,
                Oauth21TokenGenerator.ComputeHash(accessToken)))
            .UniqueResult();

        if (data == null
            || data.GetBoolean(accessTokenSpec.RevokedBfield.EntityFieldName)
            || data.GetDateTimeOffset(accessTokenSpec.ExpiresAtBfield.EntityFieldName) <= runningContext.StartingTime)
        {
            return false;
        }

        info = new Oauth21TokenInfo
        {
            Id = data.Id,
            IdentityId = data.GetComb(accessTokenSpec.IdentityIdBfield.EntityFieldName),
            LoginableId = data.GetDataKey(accessTokenSpec.LoginableBfield.EntitySicite).Id,
            ClientId = data.GetString(accessTokenSpec.ClientIdBfield.EntityFieldName),
            Scope = data.GetString(accessTokenSpec.ScopeBfield.EntityFieldName),
            ExpiresAt = data.GetDateTimeOffset(accessTokenSpec.ExpiresAtBfield.EntityFieldName),
        };
        return true;
    }

    /// <summary>
    /// 吊销指定登录账号的全部访问令牌与刷新令牌（用于平台会话失效时）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="reason">吊销原因。</param>
    /// <returns>吊销的令牌数量。</returns>
    public int RevokeTokensOfUser(IRunningContext runningContext, Comb loginableId, string reason)
    {
        if (loginableId.IsEmpty)
        {
            return 0;
        }

        int count = RevokeAll(runningContext, accessTokenSpec.EntityName,
            accessTokenSpec.LoginableBfield.EntitySicite,
            accessTokenSpec.RevokedBfield.EntityFieldName,
            accessTokenSpec.RevokedReasonBfield.EntityFieldName, loginableId, reason);

        count += RevokeAll(runningContext, refreshTokenSpec.EntityName,
            refreshTokenSpec.LoginableBfield.EntitySicite,
            refreshTokenSpec.RevokedBfield.EntityFieldName,
            refreshTokenSpec.RevokedReasonBfield.EntityFieldName, loginableId, reason);

        return count;
    }

    #endregion

    #region 内部实现

    /// <summary>
    /// 校验客户端及其密钥，返回客户端信息。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">令牌请求。</param>
    /// <returns>客户端信息。</returns>
    private Oauth21ClientInfo RequiredClient(IRunningContext runningContext, Oauth21TokenRequest request)
    {
        if (string.IsNullOrEmpty(request.ClientId))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidClient, "缺少 client_id。");
        }

        Oauth21ClientInfo client;
        if (!TryGetClient(runningContext, request.ClientId, out client))
        {
            throw new Oauth21Exception(Oauth21Error.InvalidClient, "客户端不存在或已停用。");
        }

        // 机密客户端必须出示正确的密钥；公开客户端（摘要为空）跳过。
        if (!string.IsNullOrEmpty(client.ClientSecretHash))
        {
            string provided = request.ClientSecret == null
                ? string.Empty
                : Oauth21TokenGenerator.ComputeHash(request.ClientSecret);
            if (!Oauth21TokenGenerator.FixedTimeEquals(provided, client.ClientSecretHash))
            {
                throw new Oauth21Exception(Oauth21Error.InvalidClient, "客户端密钥不正确。");
            }
        }

        return client;
    }

    /// <summary>
    /// 签发一对新的访问令牌与刷新令牌。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="request">令牌请求（提供有效期）。</param>
    /// <param name="clientId">客户端标识。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="identityId">平台会话标识。</param>
    /// <param name="scope">授权范围。</param>
    /// <param name="rotatedFromId">轮换来源（无来源时传 <see cref="Comb.Empty"/>）。</param>
    /// <returns>令牌对。</returns>
    private Oauth21TokenPair IssueTokenPair(IRunningContext runningContext, Oauth21TokenRequest request,
        string clientId, Comb loginableId, Comb identityId, string scope, Comb rotatedFromId)
    {
        DateTimeOffset now = runningContext.StartingTime;
        TimeSpan accessLifetime = request.AccessTokenLifetime > TimeSpan.Zero
            ? request.AccessTokenLifetime
            : DefaultAccessTokenLifetime;
        TimeSpan refreshLifetime = request.RefreshTokenLifetime > TimeSpan.Zero
            ? request.RefreshTokenLifetime
            : DefaultRefreshTokenLifetime;

        string accessToken = Oauth21TokenGenerator.CreateToken();
        string refreshToken = Oauth21TokenGenerator.CreateToken();
        DataKey loginableKey = CreateLoginableKey(loginableId);

        Edata accessData = accessTokenSpec.Bentity.CreateNew(runningContext, Comb.NewComb());
        accessData[accessTokenSpec.TokenHashBfield.EntityFieldName] = Oauth21TokenGenerator.ComputeHash(accessToken);
        accessData[accessTokenSpec.ClientIdBfield.EntityFieldName] = clientId ?? string.Empty;
        accessData.SetDataKey(accessTokenSpec.LoginableBfield.EntitySicite, loginableKey);
        accessData[accessTokenSpec.IdentityIdBfield.EntityFieldName] = identityId;
        accessData[accessTokenSpec.ScopeBfield.EntityFieldName] = scope ?? string.Empty;
        accessData[accessTokenSpec.CreatedAtBfield.EntityFieldName] = now;
        accessData[accessTokenSpec.ExpiresAtBfield.EntityFieldName] = now.Add(accessLifetime);
        accessData[accessTokenSpec.RevokedBfield.EntityFieldName] = false;
        EdataAddCommand.Execute(runningContext, accessData);

        Edata refreshData = refreshTokenSpec.Bentity.CreateNew(runningContext, Comb.NewComb());
        refreshData[refreshTokenSpec.TokenHashBfield.EntityFieldName] = Oauth21TokenGenerator.ComputeHash(refreshToken);
        refreshData[refreshTokenSpec.ClientIdBfield.EntityFieldName] = clientId ?? string.Empty;
        refreshData.SetDataKey(refreshTokenSpec.LoginableBfield.EntitySicite, loginableKey);
        refreshData[refreshTokenSpec.IdentityIdBfield.EntityFieldName] = identityId;
        refreshData[refreshTokenSpec.ScopeBfield.EntityFieldName] = scope ?? string.Empty;
        refreshData[refreshTokenSpec.CreatedAtBfield.EntityFieldName] = now;
        refreshData[refreshTokenSpec.ExpiresAtBfield.EntityFieldName] = now.Add(refreshLifetime);
        refreshData[refreshTokenSpec.RevokedBfield.EntityFieldName] = false;
        if (!rotatedFromId.IsEmpty)
        {
            refreshData[refreshTokenSpec.RotatedFromIdBfield.EntityFieldName] = rotatedFromId;
        }
        EdataAddCommand.Execute(runningContext, refreshData);

        return new Oauth21TokenPair
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            ExpiresIn = (int)accessLifetime.TotalSeconds,
            Scope = scope,
        };
    }

    /// <summary>
    /// 按登录账号批量吊销某张令牌表内尚未吊销的记录。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="entityName">令牌实体名。</param>
    /// <param name="sicite">登录账号外键。</param>
    /// <param name="revokedFieldName">吊销标志字段名。</param>
    /// <param name="reasonFieldName">吊销原因字段名。</param>
    /// <param name="loginableId">登录账号标识。</param>
    /// <param name="reason">吊销原因。</param>
    /// <returns>吊销的记录数。</returns>
    private static int RevokeAll(IRunningContext runningContext, string entityName, EntitySicite sicite,
        string revokedFieldName, string reasonFieldName, Comb loginableId, string reason)
    {
        IList<Edata> list = runningContext.Actuator<IDao>()
            .CreateCriteria(entityName).SetDefaultIncludeLong(true)
            .Add(VariableExpression.Eq(sicite.LocalIdFieldName, loginableId))
            .Add(VariableExpression.Eq(revokedFieldName, false))
            .List();

        int count = 0;
        foreach (Edata item in list)
        {
            item[revokedFieldName] = true;
            item[reasonFieldName] = reason ?? string.Empty;
            EdataModifyCommand.Execute(runningContext, item);
            count++;
        }

        return count;
    }

    /// <summary>
    /// 由登录账号标识构造外键。
    /// </summary>
    /// <param name="loginableId">登录账号标识。</param>
    /// <returns>登录账号外键。</returns>
    private DataKey CreateLoginableKey(Comb loginableId)
    {
        return new DataKey(loginableSpec.Bentity.Entity.Sn, loginableId);
    }

    /// <summary>
    /// 把字符串集合序列化为 JSON 数组文本。
    /// <para>
    /// 刻意<b>不用</b>「每行一项」：短文本列（如 <c>GrantTypes</c>，nvarchar(200)）在平台写入时
    /// 会把换行折叠掉（实测存成 <c>authorization_coderefresh_token</c>），多个值会粘连成一个；
    /// 而长文本列会落成 <c>ntext</c>，读取侧又取不到。JSON 数组不含换行，任何列长下都稳定。
    /// </para>
    /// </summary>
    /// <param name="values">字符串集合。</param>
    /// <returns>JSON 数组文本。</returns>
    private static string JoinLines(IList<string> values)
    {
        List<string> items = new List<string>();
        if (values != null)
        {
            foreach (string value in values)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    items.Add(value.Trim());
                }
            }
        }

        return JsonSerializer.Serialize(items);
    }

    /// <summary>
    /// 把 JSON 数组文本还原为字符串集合；无法解析时按「每行一项」兼容旧数据。
    /// </summary>
    /// <param name="text">JSON 数组文本。</param>
    /// <returns>字符串集合。</returns>
    private static IList<string> SplitLines(string text)
    {
        List<string> result = new List<string>();
        if (string.IsNullOrEmpty(text))
        {
            return result;
        }

        try
        {
            List<string> items = JsonSerializer.Deserialize<List<string>>(text);
            if (items != null)
            {
                foreach (string item in items)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        result.Add(item.Trim());
                    }
                }
            }

            return result;
        }
        catch (JsonException)
        {
            // 兼容历史「每行一项」数据（当时多值会被折叠，能拆出几个就几个）。
            foreach (string line in text.Split('\n'))
            {
                string trimmed = line.Trim();
                if (trimmed.Length > 0)
                {
                    result.Add(trimmed);
                }
            }

            return result;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void OnStart(IRunningContext runningContext)
    {
        base.OnStart(runningContext);

        clientSpec = BentitySpec.Get<Oauth21ClientBentitySpec>(runningContext);
        authorizationCodeSpec = BentitySpec.Get<Oauth21AuthorizationCodeBentitySpec>(runningContext);
        accessTokenSpec = BentitySpec.Get<Oauth21AccessTokenBentitySpec>(runningContext);
        refreshTokenSpec = BentitySpec.Get<Oauth21RefreshTokenBentitySpec>(runningContext);
        loginableSpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
    }

    #endregion
}
