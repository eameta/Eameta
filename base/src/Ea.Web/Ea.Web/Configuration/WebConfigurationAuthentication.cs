using Ea.Authentication;
using Ea.Authentication.Configuration;
using Ea.Data;
using Ea.Web;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebConfigurationAuthentication
    {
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
