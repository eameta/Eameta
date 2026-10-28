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
using Ea.Authentication.Configuration;
using Ea.Authentication.Hmac;
using Ea.Data;
using Ea.Security;
using Ea.Web;
using Ea.Web.Authentication;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebConfigurationAuthentication
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal const string DEFAULT_COOKIE_NAME_SESSION = "ea_session";

        /// <summary>
        /// 
        /// </summary>
        internal const string DEFAULT_COOKIE_NAME_LOGIN_NAME = "ea_login_name";

        /// <summary>
        /// 
        /// </summary>
        internal const string DEFAULT_QUERY_PARAM_NAME_SESSION = "ea_session";

        /// <summary>
        /// 
        /// </summary>
        internal const string NODE_NAME = "Authentication";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        internal WebConfigurationAuthentication(XmlNode xmlNode)
        {
            if (xmlNode == null)
            {
                return;
            }

            IdentityCookieName = XmlUtil.ReadAttr(xmlNode, nameof(IdentityCookieName), DEFAULT_COOKIE_NAME_SESSION).Trim();
            LoginNameCookieName = XmlUtil.ReadAttr(xmlNode, nameof(LoginNameCookieName), DEFAULT_COOKIE_NAME_LOGIN_NAME).Trim();
            IdentityQueryStringName = XmlUtil.ReadAttr(xmlNode, nameof(IdentityQueryStringName), DEFAULT_QUERY_PARAM_NAME_SESSION).Trim();
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdentityCookieName
        {
            get;
            set;
        } = DEFAULT_COOKIE_NAME_SESSION;

        /// <summary>
        /// 
        /// </summary>
        public string LoginNameCookieName
        {
            get;
            set;
        } = DEFAULT_COOKIE_NAME_LOGIN_NAME;

        /// <summary>
        /// 会话请求参数名
        /// </summary>
        public string IdentityQueryStringName
        {
            get;
            set;
        } = DEFAULT_QUERY_PARAM_NAME_SESSION;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlElement rootNode = XmlUtil.CreateChildElement(parentNode, NODE_NAME);
            XmlUtil.AddAttribute(rootNode, nameof(IdentityCookieName), IdentityCookieName);
            XmlUtil.AddAttribute(rootNode, nameof(IdentityQueryStringName), IdentityQueryStringName);
            XmlUtil.AddAttribute(rootNode, nameof(LoginNameCookieName), LoginNameCookieName);
        }

        #region 获取会话

        /// <summary>
        /// 获取会话，找不到时返回空值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public Comb GetIdentityId(IRunningContext runningContext, HttpContext httpContext)
        {
            Comb sessionId;

            // 降低Cookie的优先级，即最后才通过Cookie获取会话
            bool cookieDegraded = IsSessionCookieDegraded(httpContext);

            // 通过Http头获取

            // 通过QueryString获取
            if (TryGetSessionIdByQueryString(httpContext, out sessionId))
            {
                return sessionId;
            }

            if (!cookieDegraded)
            {
                // 通过Cookie获取
                if (TryGetSessionIdByCookie(httpContext, out sessionId))
                {
                    return sessionId;
                }
            }

            // 通过长效、临时等身份验证票获取

            // Cookie降级时，通过Cookie获取
            if (cookieDegraded)
            {
                // 通过Cookie获取
                if (TryGetSessionIdByCookie(httpContext, out sessionId))
                {
                    return sessionId;
                }
            }

            // 通过API秘钥
            if (TryGetByApiKey(runningContext, httpContext, out sessionId))
            {
                return sessionId;
            }

            // 尝试HMAC身份认证
            if (TryGetByHmac(runningContext, httpContext, out sessionId, out string errMsg))
            {
                return sessionId;
            }

            return Comb.Empty;
        }

        /// <summary>
        /// 降低Cookie的优先级，即最后才通过Cookie获取会话，
        /// 常用于其它客户端定期通过临时或长效身份票验证的情况，
        /// 如果不降低会话的有效期，就会因为会话过期而导致验证失败。
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        private bool IsSessionCookieDegraded(HttpContext httpContext)
        {
            return false;
        }

        #region 路径参数方式

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        private bool TryGetSessionIdByQueryString(HttpContext httpContext, out Comb identityId)
        {
            string identityIdString;
            if (httpContext.Request.Query.TryGetString(DEFAULT_QUERY_PARAM_NAME_SESSION, out identityIdString))
            {
                return Plain.TryDeserialize(identityIdString, out identityId);
            }
            identityId = Comb.Empty;
            return false;
        }

        #endregion

        #region Cookie方式

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        private bool TryGetSessionIdByCookie(HttpContext httpContext, out Comb identityId)
        {
            string identityIdString;
            if (httpContext.Request.TryGetCookie(IdentityCookieName, out identityIdString))
            {
                identityId = Plain.DeserializeComb(identityIdString);
                return true;
            }

            identityId = Comb.Empty;
            return false;
        }

        #endregion

        #region 通过API秘钥

        /// <summary>
        /// API秘钥
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        private bool TryGetByApiKey(IRunningContext runningContext, HttpContext httpContext, out Comb identityId)
        {
            HttpRequest request = httpContext.Request;
            string authorization = request.Headers.Authorization;

            if (string.IsNullOrWhiteSpace(authorization))
            {
                identityId = default;
                return false;
            }

            authorization = authorization.Trim();
            if (!authorization.StartsWith("ApiKey ", StringComparison.InvariantCultureIgnoreCase) || authorization.Length < 39)
            {
                identityId = default;
                return false;
            }

            string apiKeyString = authorization.Substring(8);
            Comb apiKey = Comb.Parse(apiKeyString);
            if (apiKey.IsEmpty)
            {
                identityId = default;
                return false;
            }

            PcBrowserClient client = ClientManager.GetInstance(runningContext.Kernel).Get<PcBrowserClient>();
            Identity identity = runningContext.Service<IIdentityService>().LoginByApiKey(runningContext, client, apiKey, httpContext.Request.Ip, httpContext.Request.IsLocal);
            identityId = identity.Id;
            return true;
        }

        #endregion

        #region HMAC方式

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="identityId"></param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        private bool TryGetByHmac(IRunningContext runningContext, HttpContext httpContext, out Comb identityId, out string errMsg)
        {
            HttpRequest request = httpContext.Request;

            (HashType HashType, Comb AccessKey, string Nonce, long Timestamp, string Signature) authorization;
            try
            {
                if (!TryParseAuthorization(runningContext, request.Headers.Authorization, out authorization, out errMsg))
                {
                    identityId = default;
                    return false;
                }
            }
            catch(Exception ex)
            {
                Logger.Warn("HMAC分析Authorization时发生异常", ex);
                identityId = default;
                errMsg = "Authorization格式异常";
                return false;
            }

            if (request.IsHttpMethodGet)
            {
                return TryGetByHmacGet(runningContext, request, authorization, out identityId, out errMsg);
            }
            else if (request.IsHttpMethodPOST)
            {
                return TryGetByHmacPost(runningContext, request, authorization, out identityId, out errMsg);
            }

            identityId = default;
            errMsg = null;
            return false;
        }

        #region 分析Authorization

        /// <summary>
        /// 分析Authorization
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="authorization"></param>
        /// <param name="result"></param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        private static bool TryParseAuthorization(IRunningContext runningContext, string authorization, out (HashType HashType, Comb AccessKey, string Nonce, long Timestamp, string Signature) result, out string errMsg)
        {
            if (string.IsNullOrWhiteSpace(authorization) || !authorization.StartsWith("EA-HMAC"))
            {
                result = default;
                errMsg = "Authorization内容为空或格式错误";
                return false;
            }

            HashType hashType;

            int spacePosition = authorization.IndexOf(' ');
            string[] nameValues = authorization.Substring(spacePosition + 1).Split(',');
            if (nameValues.Length != 4)
            {
                result = default;
                errMsg = "Authorization格式错误";
                return false;
            }

            Comb accessKey = Comb.Empty;
            string nonce = null;
            long timestamp = 0;
            string signature = null;
            foreach (string nameValue in nameValues)
            {
                int equalsIndex = nameValue.IndexOf("=");
                if (equalsIndex == -1)
                {
                    result = default;
                    errMsg = "Authorization格式错误";
                    return false;
                }

                string name = nameValue.Substring(0, equalsIndex);
                string value = nameValue.Substring(equalsIndex + 1);
                switch (name)
                {
                    case nameof(result.AccessKey):
                        accessKey = Comb.Parse(value);
                        break;

                    case nameof(result.Nonce):
                        nonce = value;
                        break;

                    case nameof(result.Timestamp):
                        timestamp = long.Parse(value);
                        break;

                    case nameof(result.Signature):
                        signature = value;
                        break;

                    default:
                        result = default;
                        errMsg = $"Authorization格式错误：未知参数";
                        return false;
                }
            }

            if (accessKey.IsEmpty)
            {
                result = default;
                errMsg = $"Authorization格式错误：缺少AccessKey";
                return false;
            }

            if (string.IsNullOrEmpty(nonce))
            {
                result = default;
                errMsg = $"Authorization格式错误：缺少Nonce";
                return false;
            }

            if (timestamp == 0L)
            {
                result = default;
                errMsg = $"Authorization格式错误：缺少Timestamp";
                return false;
            }

            if (string.IsNullOrWhiteSpace(signature))
            {
                result = default;
                errMsg = $"Authorization格式错误：缺少Signature";
                return false;
            }

            if (Math.Abs(timestamp - DateTimeUtil.GetUnixTimestamp(DateTime.UtcNow)) > HmacUtil.TIMESTAMP_RANGE)
            {
                result = default;
                errMsg = $"请求已过期";
                return false;
            }

            IHmacClientService clientService = runningContext.Service<IHmacClientService>();
            if (!clientService.Contains(accessKey))
            {
                result = default;
                errMsg = $"Access Key不存在";
                return false;
            }

            // 签名算法取自该HMAC客户端上登记的"签名算法"
            hashType = clientService.Get(accessKey).SignType;

            if (!runningContext.Service<IHmacNonceService>().CheckNonce(runningContext, accessKey, nonce))
            {
                result = default;
                errMsg = "重复发起请求";
                return false;
            }

            result = (hashType, accessKey, nonce, timestamp, signature);
            errMsg = null;
            return true;
        }

        #endregion

        #region GET

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="authorization"></param>
        /// <param name="identityId"></param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        private bool TryGetByHmacGet(IRunningContext runningContext, HttpRequest httpRequest, (HashType HashType, Comb AccessKey, string Nonce, long Timestamp, string Signature) authorization, out Comb identityId, out string errMsg)
        {
            string path = httpRequest.UnrewritedPath;

            SortedDictionary<string, string> sortedNameValues = new SortedDictionary<string, string>();
            foreach(string key in httpRequest.Query.AllKeys)
            {
                sortedNameValues.Add(key, httpRequest.Query.GetString(key));
            }

            StringBuilder querystringBuilder = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in sortedNameValues)
            {
                if (querystringBuilder.Length > 0)
                {
                    querystringBuilder.Append("&");
                }
                querystringBuilder.Append(pair.Key).Append("=").Append(pair.Value);
            }

            StringBuilder contentBuilder = new StringBuilder();
            contentBuilder
                .Append("GET").Append('\n')
                .Append(path).Append('\n')
                .Append(authorization.AccessKey.ToString()).Append('\n')
                .Append(authorization.Nonce).Append('\n')
                .Append(authorization.Timestamp.ToString()).Append('\n')
                .Append(querystringBuilder.ToString()).Append('\n');

            HmacClient hmacClient = runningContext.Service<IHmacClientService>().Get(authorization.AccessKey);

            string hash = HashUtil.ComputeHmac(authorization.HashType, BinaryFormatType.Hex, hmacClient.SecretKey, contentBuilder.ToString(), Encoding.UTF8);
            if (hash != authorization.Signature)
            {
                identityId = default;
                errMsg = "签名错误";
                return false;
            }

            identityId = hmacClient.EnsureIdentity(runningContext, httpRequest.Ip).Id;
            errMsg = null;
            return true;
        }

        #endregion

        #region POST

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="authorization"></param>
        /// <param name="identityId"></param>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        private bool TryGetByHmacPost(IRunningContext runningContext, HttpRequest httpRequest, (HashType HashType, Comb AccessKey, string Nonce, long Timestamp, string Signature) authorization, out Comb identityId, out string errMsg)
        {
            string path = httpRequest.UnrewritedPath;

            Stream stream = httpRequest.Body;
            stream.Seek(0, SeekOrigin.Begin);
            using StreamReader reader = new StreamReader(stream, encoding: Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
            string body = reader.ReadToEnd();

            StringBuilder contentBuilder = new StringBuilder();
            contentBuilder
                .Append("POST").Append('\n')
                .Append(path).Append('\n')
                .Append(authorization.AccessKey.ToString()).Append('\n')
                .Append(authorization.Nonce).Append('\n')
                .Append(authorization.Timestamp.ToString()).Append('\n')
                .Append(body).Append('\n');

            HmacClient hmacClient = runningContext.Service<IHmacClientService>().Get(authorization.AccessKey);

            string hash = HashUtil.ComputeHmac(authorization.HashType, BinaryFormatType.Hex, hmacClient.SecretKey, contentBuilder.ToString(), Encoding.UTF8);
            if (hash != authorization.Signature)
            {
                identityId = default;
                errMsg = "签名错误";
                return false;
            }

            identityId = hmacClient.EnsureIdentity(runningContext, httpRequest.Ip).Id;
            errMsg = null;
            return true;
        }

        #endregion

        #endregion

        #endregion

        #region Cookie相关操作

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        private string GetCookiePath(HttpContext httpContext)
        {
            return string.IsNullOrEmpty(httpContext.Request.PathBase) ? "/" : $"{httpContext.Request.PathBase}/";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="identityId"></param>
        public void SetIdentityCookie(HttpContext httpContext, Comb identityId)
        {
            httpContext.Response.Cookies.Append(IdentityCookieName,
                Plain.Serialize(identityId),
                new Microsoft.AspNetCore.Http.CookieOptions() { Path = GetCookiePath(httpContext), HttpOnly = true });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        public void DeleteIdentityCookie(HttpContext httpContext)
        {
            httpContext.Response.Cookies.Delete(IdentityCookieName, new Microsoft.AspNetCore.Http.CookieOptions() { Path = GetCookiePath(httpContext) });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="value"></param>
        public void SetLoginNameCookie(HttpContext httpContext, string value)
        {
            httpContext.Response.Cookies.Append(LoginNameCookieName,
                value,
                new Microsoft.AspNetCore.Http.CookieOptions() { Path = GetCookiePath(httpContext), Expires = new DateTimeOffset().AddMonths(3) });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        public void DeleteLoginNameCookie(HttpContext httpContext)
        {
            httpContext.Response.Cookies.Delete(LoginNameCookieName, new Microsoft.AspNetCore.Http.CookieOptions() { Path = GetCookiePath(httpContext) });
        }

        #endregion
    }
}
