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

using Ea.Authentication;
using Ea.Authentication.Sso;
using Ea.Security;
using System;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;

namespace Ea.Web.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(SsoConst.WEB_PARAM_CLIENT, typeof(Guid), true)]
    [QueryString(SsoConst.WEB_PARAM_CODE, typeof(Guid), true)]
    [QueryString(SsoConst.WEB_PARAM_NONCE, typeof(string), true)]
    [QueryString(SsoConst.WEB_PARAM_TIMESTAMP, typeof(long), true)]
    [QueryString(SsoConst.WEB_PARAM_SIGN, typeof(string), true)]
    [GuidAttribute("8b3c9303-85d9-425a-a18d-53c2ccd6715f")] //03933c8bd9855a42a18d53c2ccd6715f
    public sealed class GetSsoInfo : AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            // 验证时间戳
            long timestamp = QueryString.Get<long>(SsoConst.WEB_PARAM_TIMESTAMP);
            if (new DateTime(timestamp) < DateTime.Now.AddHours(-1))
            {
                throw new AuthenticationException("单点登录签名已失效，请重新发起或修正双方时间。");
            }

            // 验证签名
            Comb clientId = QueryString.Get<Comb>(SsoConst.WEB_PARAM_CLIENT);
            SsoClient ssoClient = SsoClient.Get(RunningContext, clientId);
            Comb code = QueryString.Get<Comb>(SsoConst.WEB_PARAM_CODE);
            string nonce = QueryString.Get<string>(SsoConst.WEB_PARAM_NONCE);
            string sign = QueryString.Get<string>(SsoConst.WEB_PARAM_SIGN);
            if (!ssoClient.CheckSign(code, nonce, timestamp, sign))
            {
                throw new AuthenticationException("签名错误。");
            }

            // 根据Code获取信息，并返回
            Comb identityId = ssoClient.GetIdentityIdByCode(RunningContext, code);
            Identity identity;
            if (!Service<IIdentityService>().TryGet(RunningContext, identityId, out identity))
            {
                throw new AuthenticationException("会话已失效，请重新登录。");
            }

            SsoInfo ssoInfo = new SsoInfo();
            ssoInfo.UserKey = identity.UserKey;
            ssoInfo.LoginName = identity.LoginName;
            ssoInfo.IdentityId = identityId;
            ssoInfo.LoginableId = identity.LoginableId;
            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(RunningContext);
            ssoInfo.SsoId = Inquiry.Get(RunningContext, identity.LoginableKey).GetString(loginableBentitySpec.SsoIdBfield.EntityFieldName);
            string xml = XmlUtil.Serialize(Kernel, ssoInfo);
            if (ssoClient.HasSecretKey)
            {
                ReturnPlain(Convert.ToBase64String(Sm4Crypt.Encrypt(Formatter.HexToBytes(ssoClient.SecretKey), Encoding.UTF8.GetBytes(xml))));
            }
            else
            {
                ReturnXml(xml);
            }
        }
    }
}
