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
            httpContext.Response.Redirect(urlBuilder.ToUrl(kernel, Encoding.UTF8));
        }

        #region 特殊写入

        /// <summary>
        /// 写入Json并结束输出
        /// </summary>
        /// <param name="json"></param>
        public void WriteEndJson(JsonDictionary json)
        {
            if (IsCancellationRequested)
            {
                return;
            }

            Response.Clear();
            Response.ContentType = $"{AbstractHttpHandler.CONTENT_TYPE_JSON}; charset=utf-8";
            Response.Write(json.ToString());
            Cancel();
        }

        /// <summary>
        /// 写入回退的Json并结束
        /// </summary>
        public void WriteJson4Return()
        {
            WriteEndJson(new JsonDictionary().Add("action", "Return"));
        }

        /// <summary>
        /// 写入重置的Json并结束
        /// </summary>
        public void WriteJson4Reset()
        {
            WriteEndJson(new JsonDictionary().Add("action", "Reset"));
        }

        /// <summary>
        /// 写入重载的Json并结束
        /// </summary>
        public void WriteJson4Reload()
        {
            WriteEndJson(new JsonDictionary().Add("action", "Reload"));
        }

        /// <summary>
        /// 写入跳转的Json并结束
        /// </summary>
        /// <param name="url"></param>
        /// <param name="history"></param>
        /// <param name="data"></param>
        public void WriteJson4Redirect(string url, bool history = false, JsonDictionary data = null)
        {
            WriteEndJson(new JsonDictionary()
                .Add("action", "Redirect")
                .Add("url", url)
                .Add("history", history)
                .AddIfNotNull("data", data));
        }

        /// <summary>
        /// 写入跳转的Json并结束
        /// </summary>
        /// <param name="url"></param>
        /// <param name="history"></param>
        /// <param name="data"></param>
        public void WriteJson4TopRedirect(string url)
        {
            WriteEndJson(new JsonDictionary()
                .Add("action", "Redirect")
                .Add("url", url)
                .Add("top", true));
        }

        /// <summary>
        /// 写入跳转的Json并结束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="urlBuilder"></param>
        /// <param name="history"></param>
        /// <param name="data"></param>
        public void WriteJson4Redirect(IRunningContext runningContext, UrlBuilder urlBuilder, bool history = false, JsonDictionary data = null)
        {
            WriteEndJson(new JsonDictionary()
                .Add("action", "Redirect")
                .Add("url", urlBuilder.ToAbsoluteUrl(runningContext, Request))
                .Add("history", history)
                .AddIfNotNull("data", data));
        }

        /// <summary>
        /// 写入关闭对话框的Json并结束
        /// </summary>
        /// <param name="followupAction"></param>
        public void WriteJson4CloseModal(ButtonFollowupAction followupAction)
        {
            WriteEndJson(new JsonDictionary().Add("action", "CloseModal").Add("followupAction", followupAction.ToString()));
        }

        /// <summary>
        /// 写入调用函数及参数的Json并结束
        /// </summary>
        /// <param name="func">函数名</param>
        /// <param name="args">参数数组</param>
        public void WriteJson4Func(string func, JsonArray args = null)
        {
            WriteEndJson(new JsonDictionary().Add("action", "Func").Add("name", func).Add("args", args ?? new JsonArray()));
        }

        /// <summary>
        /// 写入微提醒的Json并结束
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="ex"></param>
        public void WriteJson4Toast(IRunningContext runningContext, Exception ex)
        {
            WriteEndJson(new JsonDictionary()
                .Add("action", "Toast")
                .Add("text", ex.Message));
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

        private const string EA_HTTPCONTEXT = "EA_HTTPCONTEXT";
        private const string EA_HTTPCONTEXT_HISTORY = "EA_HTTPCONTEXT_HISTORY";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static HttpContext PeepCurrent()
        {
            return CallContext.GetData(EA_HTTPCONTEXT) as HttpContext;
        }

        /// <summary>
        /// 
        /// </summary>
        public static HttpContext Current
        {
            get
            {
                object current = CallContext.GetData( EA_HTTPCONTEXT );
                if ( current == null )
                {
                    throw new WebException("Current HttpContext is null.");
                }

                try
                {
                    return (HttpContext)current;
                }
                catch ( InvalidCastException ex )
                {
                    throw new WebException(String.Format("Fail to cast {0} to type \"HttpContext\".", current), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        public static void AddCurrent(HttpContext httpContext)
        {
            object current = CallContext.GetData(EA_HTTPCONTEXT);
            if (current != null)
            {
                // 存储原上下文到历史上下文中
                List<HttpContext> history = (List<HttpContext>) CallContext.GetData(EA_HTTPCONTEXT_HISTORY);
                if (history == null)
                {
                    CallContext.SetData(EA_HTTPCONTEXT_HISTORY, history = new List<HttpContext>());
                }
                history.Add((HttpContext) current);
            }
            CallContext.SetData(EA_HTTPCONTEXT, httpContext);
        }

        #endregion
    }
}
