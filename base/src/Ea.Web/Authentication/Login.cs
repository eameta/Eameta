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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Dxl;
using Ea.Authentication;
using Ea.Json;
using Ea.Web.Properties;
using Ea.Web.Configuration;
using Ea.Authorization;
using Ea.Net;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [ApiAttribute(Ea.Net.WebRequestMethod.POST, typeof(Credentials), typeof(AuthenticatingReturn))]
    [DesignIgnore]
    [GuidAttribute("5bf06c03-ed8d-4eb2-81b1-d32f9e25c876")] //036cf05b8dedb24e81b1d32f9e25c876
    public sealed class Login: AbstractApiHandler<AuthenticatingReturn, AuthenticatingResult>
    {
        /// <summary>
        /// 
        /// </summary>
        protected override ApiProcessResult<AuthenticatingResult> ProcessNew()
        {
            Credentials credentials = DeserializeInput<Credentials>();

            if (credentials.Items == null || credentials.Items.Length == 0)
            {
                // 身份凭证不足
                return new ApiProcessResult<AuthenticatingResult>(HttpStatus.BadRequest, null, null, Resources.TypeRes_Ea_Web_Authentication_Login_InvalidInput);
            }

            // 找出主要证明资料，先进行验证
            IPrimaryCredential primaryCredential = null;
            List<ICredential> otherCredentials = new List<ICredential>();
            foreach (ICredential credential in credentials.Items)
            {
                if (primaryCredential == null && credential is IPrimaryCredential)
                {
                    primaryCredential = (IPrimaryCredential)credential;
                }
                else
                {
                    otherCredentials.Add(credential);
                }
            }

            AuthenticatingResult authenticatingResult = Authenticate(primaryCredential, otherCredentials);
            if (!authenticatingResult.Success)
            {
                try
                {
                    Ea.Log.GetLogger(typeof(Login)).Audit(Ea.Logging.AuditEntry.ForEvent(
                        Ea.Logging.AuditCategory.Login, Ea.Logging.AuditAction.Login, Ea.Logging.AuditResult.Failure,
                        Ea.Logging.AuditClient.Web, string.Empty, 0,
                        $"LoginableId={authenticatingResult.LoginableId}; Reason={authenticatingResult.Reason}; ClientKey={authenticatingResult.ClientKey}",
                        "Session", authenticatingResult.LoginableId.ToString()));
                }
                catch
                {
                    // 审核日志写入失败不影响登录
                }

                // 身份认证失败
                return new ApiProcessResult<AuthenticatingResult>(HttpStatus.Unauthorized, null, null, authenticatingResult.Reason);
            }

            // 尝试获取角色（作用1：预热；作用2：提前暴露错误）
            Service<IUserRoleService>().GetRoles(RunningContext, authenticatingResult.UserKey);

            // 注册会话
            Identity identity = null;
            Transact("注册会话", trc =>
            {
                identity = Service<IIdentityService>().Login(trc,
                    authenticatingResult.LoginableId,
                    ClientManager.GetInstance(Kernel).Get(authenticatingResult.ClientKey),
                    string.Empty,
                    true,
                    true,
                    Request.Ip,
                    Request.IsLocal);
            });
            authenticatingResult.IdentityId = identity.Id;
            authenticatingResult.IdentityQueryStringName = WebConfiguration.GetCurrent(Kernel).Authentication.IdentityQueryStringName;
            // 写入Cookie
            WebConfiguration.GetCurrent(Kernel).Authentication.SetIdentityCookie(HttpContext, identity.Id);

            return new ApiProcessResult<AuthenticatingResult>(HttpStatus.OK, authenticatingResult);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="primaryCredential"></param>
        /// <param name="otherCredentials"></param>
        private AuthenticatingResult Authenticate(IPrimaryCredential primaryCredential, IEnumerable<ICredential> otherCredentials)
        {
            if (primaryCredential == null)
            {
                // 证明资料不足，无法登录
                return AuthenticatingResult.CreateFailure(Resources.TypeRes_Ea_Web_Authentication_Login_RequirePrimaryCredential);
            }

            AuthenticatingResult primaryResult = primaryCredential.Authenticate(RunningContext);
            if (primaryResult.Failure)
            {
                return primaryResult;
            }

            foreach(ICredential credential in otherCredentials)
            {
                AuthenticatingResult result = credential.Authenticate(RunningContext, primaryResult.LoginableId);
                if (result.Failure)
                {
                    return result;
                }
            }
            return primaryResult;
        }
    }
}
