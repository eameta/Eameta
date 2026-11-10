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
using System.Text;
using System.Threading;
using Ea.Authorization;
using Ea.Json;
using Ea.Net;
using Microsoft.AspNetCore.Http;

namespace Ea.Web
{
    /// <summary>
    /// 对HttpContext的封装，避免直接使用HttpContext。
    /// </summary>
    public sealed class HttpContext
    {
        internal const string ITEM_RESPONSE_COPY_FILTER = "ResponseCopyFilter(88002685)";
        internal const string ITEM_CSP_NONCE = "CspNonce";

        private readonly Microsoft.AspNetCore.Http.HttpContext httpContext;
        private readonly Comb traceId;
        private HttpResponse response;

        /// <summary>
        /// 对HttpContext的封装，避免直接使用HttpContext。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="rawForms"></param>
        /// <param name="traceId"></param>
        internal HttpContext(IRunningContext runningContext, Microsoft.AspNetCore.Http.HttpContext httpContext, IFormCollection rawForms, Comb traceId)
        {
            Request = new HttpRequest(runningContext, httpContext.Request, rawForms, traceId);
            this.httpContext = httpContext;
            this.traceId = traceId;
            CancellationTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// 
        /// </summary>
        public CancellationTokenSource CancellationTokenSource
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsCancellationRequested
        {
            get => CancellationTokenSource.IsCancellationRequested;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Cancel()
        {
            CancellationTokenSource.Cancel();
        }

        /// <summary>
        /// 
        /// </summary>
        public Microsoft.AspNetCore.Http.HttpContext Raw
        {
            get => httpContext;
        }

        /// <summary>
        /// 
        /// </summary>
        public IServiceProvider RequestServices
        {
            get => httpContext.RequestServices;
        }

        /// <summary>
        /// 跟踪标识
        /// </summary>
        public Comb TraceId
        {
            get { return traceId; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb CspNonce
        {
            get => httpContext.Items[ITEM_CSP_NONCE] as Comb? ?? Comb.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        public HttpRequest Request
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public HttpResponse Response
        {
            get { return response ??= new HttpResponse(httpContext.Response, traceId); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="url"></param>
        public void Redirect(Kernel kernel, string url)
        {
            ArgumentValidation.CheckEmpty(nameof(url), url);

            // 非本地地址
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                httpContext.Response.Redirect(url);
                return;
            }

            // 判断当前地址是否带有无刷新参数
            if (!httpContext.Request.Query.ContainsKey(WebUtil.QUERY_PARAM_PPCI))
            {
                httpContext.Response.Redirect(url);
                return;
            }

            // 加上无刷新参数
            SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(url);
            urlBuilder.Add(WebUtil.QUERY_PARAM_PPCI, httpContext.Request.Query[WebUtil.QUERY_PARAM_PPCI].ToString());

            // 页面级刷新标记一并保留
            string pageLevel = httpContext.Request.Query[WebUtil.QUERY_PARAM_PAGE_LEVEL].ToString();
            if (!string.IsNullOrEmpty(pageLevel))
            {
                urlBuilder.Add(WebUtil.QUERY_PARAM_PAGE_LEVEL, pageLevel);
            }

            httpContext.Response.Redirect(urlBuilder.ToUrl(kernel, Encoding.UTF8));
        }

        #region 特殊写入

        /// <summary>
        /// 写入Json并结束输出
        /// </summary>
        /// <param name="json"></param>
        public void WriteEndJson(JsonObject json)
        {
            if (IsCancellationRequested)
            {
                return;
            }

            Response.Clear();
            Response.ContentType = $"{AbstractBaseHttpHandler.CONTENT_TYPE_JSON}; charset=utf-8";
            Response.Write(json.ToJsonString());
            Cancel();
        }

        /// <summary>
        /// 写入Json并结束输出
        /// </summary>
        /// <param name="json"></param>
        /// <param name="statusCode"></param>
        public void WriteEndJson(JsonObject json, int statusCode)
        {
            if (IsCancellationRequested)
            {
                return;
            }

            Response.Clear();
            Response.ContentType = $"{AbstractBaseHttpHandler.CONTENT_TYPE_JSON}; charset=utf-8";
            Response.Write(json.ToJsonString());
            Response.StatusCode = statusCode;
            Cancel();
        }

        /// <summary>
        /// 写入HTML并结束输出
        /// </summary>
        /// <param name="html"></param>
        /// <param name="statusCode"></param>
        public void WriteEndHtml(string html, int statusCode)
        {
            if (IsCancellationRequested)
            {
                return;
            }

            Response.Clear();
            Response.ContentType = $"{AbstractBaseHttpHandler.CONTENT_TYPE_JSON}; charset=utf-8";
            Response.Write(html);
            Response.StatusCode = statusCode;
            Cancel();
        }

        /// <summary>
        /// 写入回退的Json并结束
        /// </summary>
        public void WriteJson4Return()
        {
            WriteEndJson(new JsonObject().AddValue("action", "Return"));
        }

        /// <summary>
        /// 写入重置的Json并结束
        /// </summary>
        public void WriteJson4Reset()
        {
            WriteEndJson(new JsonObject().AddValue("action", "Reset"));
        }

        /// <summary>
        /// 写入重载的Json并结束
        /// </summary>
        public void WriteJson4Reload()
        {
            WriteEndJson(new JsonObject().AddValue("action", "Reload"));
        }

        /// <summary>
        /// 写入跳转的Json并结束
        /// </summary>
        /// <param name="url"></param>
        /// <param name="history"></param>
        /// <param name="data"></param>
        public void WriteJson4Redirect(string url, bool history = false, JsonObject data = null)
        {
            WriteEndJson(new JsonObject()
                .AddValue("action", "Redirect")
                .AddValue("url", url)
                .AddValue("history", history)
                .AddValueIfNotNull("data", data));
        }

        /// <summary>
        /// 写入跳转的Json并结束
        /// </summary>
        /// <param name="url"></param>
        /// <param name="history"></param>
        /// <param name="data"></param>
        public void WriteJson4TopRedirect(string url)
        {
            WriteEndJson(new JsonObject()
                .AddValue("action", "Redirect")
                .AddValue("url", url)
                .AddValue("top", true));
        }

        /// <summary>
        /// 写入跳转的Json并结束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="urlBuilder"></param>
        /// <param name="history"></param>
        /// <param name="data"></param>
        public void WriteJson4Redirect(IRunningContext runningContext, UrlBuilder urlBuilder, bool history = false, JsonObject data = null)
        {
            WriteEndJson(new JsonObject()
                .AddValue("action", "Redirect")
                .AddValue("url", urlBuilder.ToAbsoluteUrl(runningContext, Request))
                .AddValue("history", history)
                .AddValueIfNotNull("data", data));
        }

        /// <summary>
        /// 写入关闭对话框的Json并结束
        /// </summary>
        /// <param name="followupAction"></param>
        public void WriteJson4CloseModal(ButtonFollowupAction followupAction)
        {
            WriteEndJson(new JsonObject().AddValue("action", "CloseModal").AddValue("followupAction", followupAction.ToString()));
        }

        /// <summary>
        /// 写入调用函数及参数的Json并结束
        /// </summary>
        /// <param name="func">函数名</param>
        /// <param name="args">参数数组</param>
        public void WriteJson4Func(string func, JsonArray args = null)
        {
            WriteEndJson(new JsonObject().AddValue("action", "Func").AddValue("name", func).Add("args", args ?? new JsonArray()));
        }

        /// <summary>
        /// 写入微提醒的Json并结束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="ex"></param>
        public void WriteJson4Toast(IRunningContext runningContext, Exception ex)
        {
            WriteEndJson(new JsonObject()
                .AddValue("action", "Toast")
                .AddValue("text", ex.Message));
        }

        /// <summary>
        /// 写入微提醒的Json并结束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="text"></param>
        public void WriteJson4Toast(IRunningContext runningContext, string text)
        {
            WriteEndJson(new JsonObject()
                .AddValue("action", "Toast")
                .AddValue("text", text));
        }

        #endregion

        /// <summary>
        ///
        /// </summary>
        public IDictionary<object, object> Items
        {
            get { return httpContext.Items; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Principal User
        {
            get { return (Principal)httpContext.User; }
            set { httpContext.User = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string BuildLog()
        {
            StringBuilder builder = new StringBuilder();

            return builder.ToString();
        }

        #region 当前上下文

        private static readonly AsyncLocal<HttpContext> _current = new AsyncLocal<HttpContext>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static HttpContext PeepCurrent()
        {
            return _current.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        public static HttpContext Current
        {
            get
            {
                var value = _current.Value;
                if (value == null )
                {
                    throw new WebException("Current HttpContext is null.");
                }
                return value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        public static void SetCurrent(HttpContext httpContext)
        {
            ArgumentValidation.CheckNull(nameof(httpContext), httpContext);
            _current.Value = httpContext;
        }

        /// <summary>
        /// 
        /// </summary>
        public static void Clear()
        {
            _current.Value = null;
        }

        #endregion
    }
}
