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
using Ea.Authorization;
using Ea.Net;
using Ea.Security;
using Ea.Web.Authorization;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;
using System.Security.Authentication;

namespace Ea.Web.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [ModuleCheckSkip]
    [DesignIgnore]
    [Presence]
    [XmlSerializable]
    [QueryString(SsoConst.WEB_PARAM_REDIRECT, typeof(string), true)]
    [QueryString(SsoConst.WEB_PARAM_CLIENT, typeof(Comb), true)]
    [QueryString(SsoConst.WEB_PARAM_NONCE, typeof(string), true)]
    [QueryString(SsoConst.WEB_PARAM_TIMESTAMP, typeof(long), true)]
    [QueryString(SsoConst.WEB_PARAM_SIGN, typeof(string), true)]
    [PageType(PageType.Special, FormType.None, PageStyle = PageStyle.None)]
    [ResponderExtension(typeof(CheckOrLoginResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("d83c9303-3fe0-43ca-a781-bf0e2ae1d2a3")] //03933cd8e03fca43a781bf0e2ae1d2a3
    public sealed class CheckOrLogin: AbstractDesignablePageControl<CheckOrLoginResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public static string BuildUrl(IRunningContext runningContext, HttpRequest httpRequest)
        {
            SsoConnectionSettings ssoConnectionSettings = SsoConnectionSettings.GetCurrent(runningContext);

            SimpleUrlBuilder callbackUrlBuilder = new SimpleUrlBuilder(ApplicationCustom.Get(runningContext).BuildInternetUrl(typeof(SsoCallback).FullName.ToLower()))
               .Add(SsoConst.WEB_PARAM_REDIRECT, httpRequest.GetPathAndQueryString());
            string callbackUrl = callbackUrlBuilder.ToUrl(runningContext);
            string nonce = Comb.NewComb().ToString();
            long timestamp = DateTime.Now.Ticks;
            string sign = SsoClient.Sign(ssoConnectionSettings.SignType, ssoConnectionSettings.ClientId, callbackUrl, nonce, timestamp, ssoConnectionSettings.SignKey);
            SimpleUrlBuilder checkOrLoginUrlBuilder = new SimpleUrlBuilder(HttpUtil.UrlCombine(ssoConnectionSettings.ServerAddress, typeof(CheckOrLogin).FullName.ToLower()))
               .Add(SsoConst.WEB_PARAM_REDIRECT, callbackUrl)
               .Add(SsoConst.WEB_PARAM_CLIENT, ssoConnectionSettings.ClientId)
               .Add(SsoConst.WEB_PARAM_NONCE, nonce)
               .Add(SsoConst.WEB_PARAM_TIMESTAMP, timestamp)
               .Add(SsoConst.WEB_PARAM_SIGN, sign);
            return checkOrLoginUrlBuilder.ToUrl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!Principal.Current.Identity.IsAuthenticated)
            {
                // 尚未登录时，呈现登录布局，并进行登录
                return;
            }

            try
            {
                long timestamp = QueryString.Get<long>(SsoConst.WEB_PARAM_TIMESTAMP);
                if (new DateTime(timestamp) < DateTime.Now.AddHours(-1))
                {
                    throw new AuthenticationException("单点登录签名已失效，请重新发起或修正双方时间。");
                }

                Comb clientId = QueryString.Get<Comb>(SsoConst.WEB_PARAM_CLIENT);
                SsoClient ssoClient = SsoClient.Get(RunningContext, clientId);

                string nonce = QueryString.Get<string>(SsoConst.WEB_PARAM_NONCE);
                string redirect = QueryString.Get<string>(SsoConst.WEB_PARAM_REDIRECT);
                string sign = QueryString.Get<string>(SsoConst.WEB_PARAM_SIGN);

                if (!ssoClient.CheckSign(redirect, nonce, timestamp, sign))
                {
                    throw new AuthenticationException("签名错误。");
                }

                // 生成Code，并回调
                Comb code = ssoClient.CreateCode(RunningContext, Principal.Current.Identity);
                string callbackNonce = Comb.NewComb().ToString();
                long callbackTimestamp = DateTime.Now.Ticks;
                string callbackSign = SsoClient.Sign(ssoClient.SignType, clientId, code, callbackNonce, callbackTimestamp, ssoClient.SignKey);
                SimpleUrlBuilder redirectUrlBuilder = new SimpleUrlBuilder(redirect)
                   .Add(SsoConst.WEB_PARAM_CODE, code)
                   .Add(SsoConst.WEB_PARAM_NONCE, callbackNonce)
                   .Add(SsoConst.WEB_PARAM_TIMESTAMP, callbackTimestamp)
                   .Add(SsoConst.WEB_PARAM_SIGN, callbackSign);

                HttpContext.Redirect(Kernel, redirectUrlBuilder.ToUrl(RunningContext));
            }
            catch (Exception ex)
            {
                Script.RegisterAfterJs(Script.GetForbidJs($"错误原因：{ex.Message}", "执行单点登录发生错误", "请检查配置后重新发起单点登录"));
            }
        }
    }
}
