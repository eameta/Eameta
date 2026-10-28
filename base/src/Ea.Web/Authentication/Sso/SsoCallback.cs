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

using Ea.Authentication.Sso;
using Ea.Net;
using System.IO;
using System.Security.Authentication;
using System;
using System.Runtime.InteropServices;
using Ea.Authentication;
using Ea.Web.Configuration;
using System.Reflection;
using Ea.Security;

namespace Ea.Web.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(SsoConst.WEB_PARAM_CODE, typeof(Comb), true)]
    [QueryString(SsoConst.WEB_PARAM_NONCE, typeof(string), true)]
    [QueryString(SsoConst.WEB_PARAM_TIMESTAMP, typeof(long), true)]
    [QueryString(SsoConst.WEB_PARAM_SIGN, typeof(string), true)]
    [GuidAttribute("b23c9303-1e70-4a91-80ec-34865e4f1bd0")] //03933cb2701e914a80ec34865e4f1bd0
    public sealed class SsoCallback: AbstractHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            try
            {
                SsoConnectionSettings ssoConnectionSettings = SsoConnectionSettings.GetCurrent(RunningContext);

                // 验证时间戳
                long timestamp = QueryString.Get<long>(SsoConst.WEB_PARAM_TIMESTAMP);
                if (new DateTime(timestamp) < DateTime.Now.AddHours(-1))
                {
                    throw new AuthenticationException("单点登录签名已失效，请重新发起或修正双方时间。");
                }

                // 验证签名
                Comb code = QueryString.Get<Comb>(SsoConst.WEB_PARAM_CODE);
                string nonce = QueryString.Get<string>(SsoConst.WEB_PARAM_NONCE);
                string sign = QueryString.Get<string>(SsoConst.WEB_PARAM_SIGN);
                string calculatedSign = SsoClient.Sign(ssoConnectionSettings.SignType, ssoConnectionSettings.ClientId, code, nonce, timestamp, ssoConnectionSettings.SignKey);
                if (calculatedSign != sign)
                {
                    throw new AuthenticationException("单点登录签名错误。");
                }

                // 根据Code获取会话详细信息（可以根据LoginName进行对应）
                string getSsoInfoNonce = Comb.NewComb().ToString();
                long getSsoInfoTimestamp = DateTime.Now.Ticks;
                string getSsoInfoSign = SsoClient.Sign(ssoConnectionSettings.SignType, ssoConnectionSettings.ClientId, code, getSsoInfoNonce, getSsoInfoTimestamp, ssoConnectionSettings.SignKey);
                SimpleUrlBuilder getSsoInfoUrlBuilder = new SimpleUrlBuilder(HttpUtil.UrlCombine(ssoConnectionSettings.ServerAddress, typeof(GetSsoInfo).FullName.ToLower()))
                   .Add(SsoConst.WEB_PARAM_CLIENT, ssoConnectionSettings.ClientId)
                   .Add(SsoConst.WEB_PARAM_CODE, code)
                   .Add(SsoConst.WEB_PARAM_NONCE, getSsoInfoNonce)
                   .Add(SsoConst.WEB_PARAM_TIMESTAMP, getSsoInfoTimestamp)
                   .Add(SsoConst.WEB_PARAM_SIGN, getSsoInfoSign);
                string ssoInfoXml = HttpRequestUtil.GetString(Kernel, getSsoInfoUrlBuilder.ToUrl(RunningContext));
                if (!string.IsNullOrEmpty(ssoConnectionSettings.SecretKey))
                {
                    ssoInfoXml = System.Text.Encoding.UTF8.GetString(Sm4Crypt.Decrypt(Formatter.HexToBytes(ssoConnectionSettings.SecretKey), Convert.FromBase64String(ssoInfoXml)));
                }
                SsoInfo ssoInfo = XmlUtil.Deserialize<SsoInfo>(Kernel, ssoInfoXml);

                // 匹配本地登录账号
                Edata loginable = ssoConnectionSettings.MatchLoginable(ssoInfo);
                if (loginable == null)
                {
                    Logger.Error(@$"根据单点登录返回信息无法匹配本地登录账号。
{ssoInfoXml}");
                    throw new AuthenticationException("单点登录无法匹配本地登录账号。");
                }
                LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(RunningContext);
                string loginName = loginable.GetString(loginableBentitySpec.LoginNameBfield.EntityFieldName);

                // 登录本地系统
                ClientManager clientManager = ClientManager.GetInstance(RunningContext.Kernel);
                // 手机浏览器登录时采用手机浏览器客户端,与 PC 端按客户端分别维持会话
                IClient client = Request.Support.IsMobile
                                    ? (IClient)clientManager.Get<MobileBrowserClient>()
                                    : (IClient)clientManager.Get<PcBrowserClient>();
                // 注册会话
                Identity identity = null;
                Transact("注册会话", trc =>
                {
                    identity = Service<IIdentityService>().Login(trc,
                        loginable.Id,
                        clientManager.Get(client.Key),
                        string.Empty,
                        true,
                        false,
                        Request.Ip,
                        Request.IsLocal);
                });
                // 写入Cookie
                WebConfiguration.GetCurrent(Kernel).Authentication.SetIdentityCookie(HttpContext, identity.Id);

                // 重定向到目标页面
                string redirect = QueryString.Get<string>(SsoConst.WEB_PARAM_REDIRECT);
                HttpContext.Redirect(Kernel, redirect);
            }
            catch (AuthenticationException ex)
            {
                Logger.Error(ex.Message, ex);
                ReturnHtml($"单点登录失败，原因为：{ex.Message}。详细情况请查阅管理后台的相关日志(TraceId:{Request.TraceId})。");
            }
            catch (Exception ex)
            {
                Logger.Error($"单点登录回调时发生未知异常：{ex.Message}", ex);
                ReturnHtml($"单点登录回调时发生未知异常。详细情况请查阅管理后台的相关日志(TraceId:{Request.TraceId})。");
            }
        }

    }
}
