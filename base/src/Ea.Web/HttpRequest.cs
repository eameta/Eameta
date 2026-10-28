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
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Ea.Authentication;
using Ea.Web.Authentication;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using FormatWith;
using Ea.Net;
using System.Reflection;
using Ea.Web.Configuration;
using Ea.Web.Resource;
using Ea.Meta;
using Ea.Web.Meta;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HttpRequest
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal static string BODY_KEY = "REQUEST_BODY";

        /// <summary>
        /// 
        /// </summary>
        public const string HEADER_IF_NONE_MATCH = "If-None-Match";

        /// <summary>
        /// 
        /// </summary>
        public const string HEADER_IF_MODIFIED_SINCE = "If-Modified-Since";

        private readonly Microsoft.AspNetCore.Http.HttpRequest raw;
        private readonly RequestNameValueAccessObject query;
        private readonly RequestNameValueAccessObject form;
        private HttpFileCollection files;
        private BrowserSupport support;
        private BrowserMedia media;
        private readonly IClient client;
        private readonly IPAddress ip;
        private readonly bool isLocal;

        private readonly AdvancedRequest advanced;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="raw"></param>
        /// <param name="rawForms"></param>
        /// <param name="traceId"></param>
        internal HttpRequest(IRunningContext runningContext, Microsoft.AspNetCore.Http.HttpRequest raw, IFormCollection rawForms, Comb traceId)
        {
#if DEBUG
            Debug.AssertIsNotNull(raw);
#endif
            Kernel kernel = runningContext.Kernel;
            this.raw = raw;
            TraceId = traceId;
            advanced = new AdvancedRequest(runningContext, raw);

            query = new RequestNameValueAccessObject(kernel, raw.Query);
            if (raw.HasFormContentType)
            {
                form = new RequestNameValueAccessObject(kernel, rawForms);
            }
            else
            {
                form = RequestNameValueAccessObject.Empty;
            }

            HttpContextUtil.ParseIp(raw, out ip, out isLocal);
        }

        /// <summary>
        /// 
        /// </summary>
        public Microsoft.AspNetCore.Http.HttpRequest Raw
        {
            get => raw;
        }

        /// <summary>
        /// Trace标识
        /// </summary>
        public Comb TraceId
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string HttpMethod
        {
            get { return raw.Method; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsHttpMethodGet
        {
            get { return String.Equals(HttpMethod, "GET", StringComparison.InvariantCultureIgnoreCase); }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsHttpMethodPOST
        {
            get { return String.Equals(HttpMethod, "POST", StringComparison.InvariantCultureIgnoreCase); }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Path
        {
            get { return raw.Path; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string PathBase
        {
            get => raw.PathBase;
        }

        #region 解析Url

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public string ResolveUrl(string url)
        {
            if (url == null)
            {
                return null;
            }

            int urlLength = url.Length;
            if (urlLength < 2)
            {
                return url;
            }

            char firstChr = url[0];
            if (firstChr != '~')
            {
                return url;
            }

            char secondChr = url[1];
            if (secondChr == '/')
            {
                return string.Concat(PathBase, url.Substring(2, urlLength - 2));
            }
            return url;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public string ResolveUrl(IRunningContext runningContext, string url)
        {
            return ResolveUrl(runningContext, url, PathBase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="url"></param>
        /// <param name="pathBase"></param>
        /// <returns></returns>
        public static string ResolveUrl(IRunningContext runningContext, string url, string pathBase)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (url == null)
            {
                return null;
            }

            int urlLength = url.Length;
            if (urlLength < 2)
            {
                return url;
            }

            char firstChr = url[0];
            if (firstChr != '~')
            {
                return url;
            }

            char secondChr = url[1];
            if (secondChr == '/')
            {
                return string.Concat(pathBase, url[1..urlLength]);
            }

            if (urlLength == 2)
            {
                return url;
            }

            char thirdChr = url[2];
            if (thirdChr != '/')
            {
                return url;
            }

            Kernel kernel = runningContext.Kernel;
            if (secondChr == 'r')
            {
                string resourceName = url[3..];
                WebResource webResource;
                if (WebResourceManager.GetInstance(kernel).TryGetByName(resourceName, out webResource))
                {
                    return webResource.GetUrl(runningContext, pathBase);
                }
            }
            else if (secondChr == 'm')
            {
                string idString = url[3..];
                try
                {
                    Comb id = Plain.DeserializeComb(idString);
                    return GetMetaFile.GetUrlBuilder(kernel, runningContext.Service<IMetaFileService>().GetFile(id)).ToAbsoluteUrl(runningContext, pathBase);
                }
                catch (Exception ex)
                {
                    // 忽略错误
                    Logger.Error(string.Format("Resolve url : \"{0}\" Error.", url), ex);
                }
            }

            return url;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public Microsoft.AspNetCore.Http.QueryString QueryString
        {
            get { return raw.QueryString; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetPathAndQueryString()
        {
            return raw.PathBase + raw.Path + raw.QueryString;
        }

        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        public IClient Client
        {
            get { return client; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IPAddress Ip
        {
            get => ip;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsLocal
        {
            get => isLocal;
        }

        /// <summary>
        /// 
        /// </summary>
        public IHeaderDictionary Headers
        {
            get { return raw.Headers; }
        }

        /// <summary>
        /// 获取指定头内容，没有时抛出异常，有多个时用逗号连接
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetHeader(string key)
        {
            StringValues values;
            if (Headers.TryGetValue(key, out values))
            {
                return values.ToString();
            }
            throw new EaException($"Not found key \"{key}\" in Headers.");
        }

        /// <summary>
        /// 
        /// </summary>
        public Stream Body
        {
            get => raw.Body;
        }

        /// <summary>
        /// 
        /// </summary>
        public RequestNameValueAccessObject Query
        {
            get { return query; }
        }

        /// <summary>
        /// 
        /// </summary>
        public RequestNameValueAccessObject Form
        {
            get { return form; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasForm
        {
            get { return raw.HasFormContentType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IFormCollection RawForm
        {
            get { return raw.Form; }
        }

        /// <summary>
        /// 
        /// </summary>
        public HttpFileCollection Files
        {
            get { return files ??= new HttpFileCollection(raw.Form.Files); }
        }

        /// <summary>
        /// 
        /// </summary>
        public BrowserSupport Support
        {
            get { return support ??= new BrowserSupport(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public BrowserMedia Media 
        {
            get { return media ??= new BrowserMedia(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public string UnrewritedPath
        {
            get => advanced.UnrewritedPath;
        }

        /// <summary>
        /// 
        /// </summary>
        public string UnrewritedUrl
        {
            get { return advanced.UnrewritedUrl; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ResponderMold ResponderMold
        {
            get { return advanced.ResponderMold; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ResponderId
        {
            get { return advanced.ResponderId; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Responder GetResponder(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return advanced.GetResponder(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        public string UserAgent
        {
            get { return raw.Headers["User-Agent"]; }
        }

        #region Cookie

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cookieName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetCookie(string cookieName, out string value)
        {
            return raw.Cookies.TryGetValue(cookieName, out value);
        }

        #endregion

        #region 缓存

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetETag()
        {
            return raw.Headers[HEADER_IF_NONE_MATCH];
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            // 通用的反射分析
            StringBuilder builder = new StringBuilder();
            builder.Append("Path: ").Append(Path).AppendLine()
                .Append("QueryString: ").Append(QueryString).AppendLine();
            return builder.ToString();
        }

        #region 私有类 - 请求高级分析缓存

        /// <summary>
        /// 求高级分析缓存
        /// </summary>
        private sealed class AdvancedRequest
        {
            private readonly string unrewritedUrl;
            private readonly ResponderMold responderMold;
            private readonly Comb responderId;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="request"></param>
            public AdvancedRequest(IRunningContext runningContext, Microsoft.AspNetCore.Http.HttpRequest request)
            {
                Kernel kernel = runningContext.Kernel;

                string reducedPath = ParseReducedPath(request.Path, out responderId);
                if (responderId == Comb.Empty)
                {
                    responderMold = TryGetResponderMold(kernel, reducedPath);
                    if (responderMold != null && responderMold.IsSingle)
                    {
                        responderId = responderMold.Id;
                    }
                }
                else
                {
                    // 通过路径直接分析出响应者标识的情况，不存在路径重写
                    responderMold = TryGetResponderMold(kernel, reducedPath);
                    if (responderId == Comb.Empty && responderMold != null && responderMold.IsSingle)
                    {
                        responderId = responderMold.Id;
                    }
                }

                // 非响应者页面，比如:Controller
                if (responderMold != null)
                {
                    ResponderKey = new ResponderKey(responderMold.Id, responderId);
                }

                try
                {
                    unrewritedUrl = GetUnrewritedUrl(runningContext, request, out string unrewritedPath);
                    UnrewritedPath = unrewritedPath;
                }
                catch (Exception ex)
                {
                    Logger.Warn("Fail to rewrite url.", ex);
                    unrewritedUrl = request.PathBase + request.Path + request.QueryString;
                    UnrewritedPath = request.Path;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public string UnrewritedPath
            {
                get;
                private set;
            }


            /// <summary>
            /// 未重写前的Url
            /// </summary>
            public string UnrewritedUrl
            {
                get { return unrewritedUrl; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="request"></param>
            /// <param name="unrewritedPath"></param>
            /// <returns></returns>
            private string GetUnrewritedUrl(IRunningContext runningContext, Microsoft.AspNetCore.Http.HttpRequest request, out string unrewritedPath)
            {
                UrlRewriting urlRewriting = MetaUtil.GetSingleton<UrlRewriting>(runningContext);
                UrlRewritingItem urlRewritingItem;
                if (urlRewriting.Items.TryGet(ResponderKey, out urlRewritingItem))
                {
                    string url = urlRewritingItem.Pattern.FormatWith((parameter, format) =>
                    {
                        StringValues stringValues;
                        if (request.Query.TryGetValue(parameter, out stringValues))
                        {
                            return new ReplacementResult(true, stringValues.ToString());
                        }
                        return new ReplacementResult(true, string.Empty);
                    });

                    unrewritedPath = "/" + url;
                    // 其它参数附加在链接后面
                    StringBuilder urlBuilder = new StringBuilder(unrewritedPath);
                    bool hasQuestionMark = urlRewritingItem.Pattern.Contains('?');
                    foreach (var keyValue in request.Query)
                    {
                        if (!urlRewritingItem.ContainsPatternParameter(keyValue.Key))
                        {
                            if (hasQuestionMark)
                            {
                                urlBuilder.Append('&');
                            }
                            else
                            {
                                urlBuilder.Append('?');
                                hasQuestionMark = true;
                            }
                            urlBuilder.Append(HttpUtil.UrlEncode(keyValue.Key))
                                .Append('=')
                                .Append(HttpUtil.UrlEncode(keyValue.Value.ToString()));
                        }
                    }
                    return request.PathBase + urlBuilder.ToString();
                }
                else
                {
                    // 无路径重写
                    unrewritedPath = request.Path;
                    return request.PathBase + request.Path + request.QueryString;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public ResponderMold ResponderMold
            {
                get { return responderMold; }
            }

            /// <summary>
            /// 
            /// </summary>
            public Comb ResponderId
            {
                get { return responderId; }
            }

            /// <summary>
            /// 
            /// </summary>
            public ResponderKey ResponderKey
            {
                get;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            public Responder GetResponder(IRunningContext runningContext)
            {
                if (responderMold == null)
                {
                    throw new ResponderException(Formatter.String(Resources.Ex_Ea_Web_HttpRequest_ResponderMoldNotFound, unrewritedUrl));
                }
                return responderMold.InternalGetResponder(runningContext, responderId);
            }

            /// <summary>
            /// 提取简化路径（即去掉应用程序根以及参数的路径）
            /// </summary>
            /// <param name="path"></param>
            /// <param name="responderId"></param>
            /// <returns></returns>
            private static string ParseReducedPath(string path, out Comb responderId)
            {
                string reducedPath = path.TrimStart('/');
                try
                {
                    int excalmatoryMarkIndex = reducedPath.IndexOf(Formatter.EXCALMATORY_MARK_CHAR);
                    if (excalmatoryMarkIndex > 0)
                    {
                        responderId = Plain.DeserializeComb(reducedPath.Substring(excalmatoryMarkIndex + 1));
                        return reducedPath.Substring(0, excalmatoryMarkIndex);
                    }
                }
                catch
                {
                    responderId = Comb.Empty;
                    return reducedPath;
                }

                responderId = Comb.Empty;
                return reducedPath;
            }

            /// <summary>
            /// 根据传入的简化路径，分析出对应的页面模板
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="reducedPath"></param>
            /// <returns></returns>
            private static ResponderMold TryGetResponderMold(Kernel kernel, string reducedPath)
            {
#if DEBUG
                Debug.AssertIsNotNull(kernel);
                Debug.AssertIsNotNull(reducedPath);
#endif

                ResponderMoldManager manager = ResponderMold.GetManager(kernel);

                // 是否是首页（通配符模式的情况）
                if (reducedPath.Length == 0)
                {
                    return manager.Get(ResponderMold.DefaultResponderType);
                }

                ResponderMold mold;

                // 尝试获取对应的页面模板
                if (manager.TryGet(reducedPath, out mold))
                {
                    return mold;
                }

                return null;
            }
        }

        #endregion
    }
}
