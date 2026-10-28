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
using System.Reflection;
using Ea.Authentication;
using Ea.Authentication.Configuration;
using Ea.Authorization;
using Ea.Web.Configuration;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 对请求进行身份认证
    /// </summary>
    internal sealed class RequestAuthenticator
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly HttpContext httpContext;
        private readonly HttpRequest request;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        public RequestAuthenticator(HttpContext httpContext)
        {
            this.httpContext = httpContext;
            request = httpContext.Request;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public Principal Authenticate(IRunningContext runningContext)
        {
            Principal principal;
            try
            {
                // 内核处于非正常状态时，采用最小验证方式
                principal = runningContext.Kernel.Status == KernelStatus.Normal
                                    ? AuthenticateOnNormal(runningContext)
                                    : AuthenticateOnAbnormal(runningContext);
            }
            catch(Exception ex)
            {
                Logger.Error("Authenticate error.", ex);
                principal = AuthenticateOnAbnormal(runningContext);
            }

            httpContext.User = principal;
            Principal.SetCurrent(principal);
            return principal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private Principal AuthenticateOnNormal(IRunningContext runningContext)
        {
            Identity identity;
            Comb identityId = WebConfiguration.GetCurrent(runningContext.Kernel).Authentication.GetIdentityId(runningContext, httpContext);
            if (identityId != Comb.Empty)
            {
                // 收集证明资料
                // 1. Cookie中的Ticket
                // 2. IP地址
                // 3. QueryString中的Ticket
                /*
                IdentityCredential identityCredential = new IdentityCredential();
                identityCredential.Id = identityId;
                identityCredential.IpAddress = httpContext.Request.UserHostAddress;
                identityCredential.IsLocal = httpContext.Request.IsLocal;
                */

                if (runningContext.Service<IIdentityService>().TryGet(runningContext, identityId, out identity))
                {
                    identity.Ip = request.Ip;
                    identity.IsLocal = request.IsLocal;
                    return PrincipalUtil.Create(runningContext, identity);
                }
            }

            PcBrowserClient client = ClientManager.GetInstance(runningContext.Kernel).Get<PcBrowserClient>();

            // 未登录时，尝试按请求IP以缺省身份免登录进入
            if (TryCreateDefaultIdentity(runningContext, client, out identity))
            {
                return PrincipalUtil.Create(runningContext, identity);
            }

            return PrincipalUtil.Create(runningContext, client, request.Ip, request.IsLocal);
        }

        /// <summary>
        /// 按请求IP尝试以缺省身份免登录进入（未配置、未启用、或该缺省身份不可用时返回false）；
        /// 会话本身由 IIdentityService 按登录账号复用，故不向客户端写回会话标识，保持按IP逐请求判定。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        private bool TryCreateDefaultIdentity(IRunningContext runningContext, IClient client, out Identity identity)
        {
            identity = null;

            DefaultPrincipals defaultPrincipals = AuthenticationConfiguration.GetCurrent(runningContext.Kernel).DefaultPrincipals;
            if (!defaultPrincipals.TryCreateIdentity(runningContext, client, request.Ip, request.IsLocal, out identity))
            {
                return false;
            }

            identity.Ip = request.Ip;
            identity.IsLocal = request.IsLocal;

            // 审计：记录以哪个IP的请求获得了哪个缺省身份
            Logger.Info($"Default principal identity created. Ip={request.Ip}, {identity.Inspect()}");

            return true;
        }

        /// <summary>
        /// 内核异常情况下的验证，只调用最少量的验证
        /// </summary>
        /// <param name="runningContext"></param>
        private Principal AuthenticateOnAbnormal(IRunningContext runningContext)
        {
            PcBrowserClient client = ClientManager.GetInstance(runningContext.Kernel).Get<PcBrowserClient>();
            return PrincipalUtil.Create(runningContext, client, request.Ip, request.IsLocal);
        }
    }
}