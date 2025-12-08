using System;
using System.IO;
using System.Text;
using System.Xml;
using Ea.Data;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Mold;
using Ea.Web.Resource;
using Ea.Web.Responsive;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public const string CONTENT_TYPE_JSON = "application/json";

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private ExpressionContext expressionContext;
        private ExpressionResource expressionResource;
        
        /// <summary>
        /// 
        /// </summary>
        public Responder Responder
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected IRunningContext RunningContext
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected Kernel Kernel
        {
            get { return RunningContext.Kernel; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T Service<T>()
        {
            return RunningContext.Service<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        protected void Transact(ICommand command)
        {
            RunningContext.Transact(command);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="command"></param>
        protected void Transact(string comment, ICommand command)
        {
            RunningContext.Transact(comment, command);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="commands"></param>
        protected void Transact(string comment, params ICommand[] commands)
        {
            RunningContext.Transact(comment, commands);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="handler"></param>
        protected void Transact(string comment, Action<ITransactionalRunningContext> handler)
        {
            RunningContext.Transact(comment, handler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected Bentity GetBentity(string entityName)
        {
            return Service<IBentityService>().Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        protected Bentity GetBentity(int sn)
        {
            return Service<IBentityService>().Get(sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        protected Entity GetEntity(string entityName)
        {
            return Service<IEntityService>().Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        protected Entity GetEntity(int sn)
        {
            return Service<IEntityService>().Get(sn);
        }

        /// <summary>
        /// 
        /// </summary>
        protected HttpContext HttpContext
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected HttpRequest Request
        {
            get { return HttpContext.Request; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected RequestNameValueAccessObject QueryString
        {
            get { return HttpContext.Request.Query; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected RequestNameValueAccessObject Form
        {
            get { return HttpContext.Request.Form; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected HttpResponse Response
        {
            get { return HttpContext.Response; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected ExpressionContext ExpressionContext
        {
            get { return expressionContext ??= CreateExpressionContext(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ExpressionContext CreateExpressionContext()
        {
            return Responder.GetExtension(RunningContext).CreateExpressionContext(RunningContext, HttpContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected ExpressionResource ExpressionResource
        {
            get { return expressionResource ??= CreateExpressionResource(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ExpressionResource CreateExpressionResource()
        {
            return Responder.GetExtension(RunningContext).ExpressionResource;
        }

        #region 执行方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        internal void InternalProcessRequest(IRunningContext runningContext, HttpContext httpContext)
        {
            Debug.Assert(runningContext != null);
            Debug.Assert(httpContext != null);

            RunningContext = runningContext;
            HttpContext = httpContext;

            ResponderExtension responderExtension = Responder.GetExtension(RunningContext);

            // 执行响应者上的动作集
            if (responderExtension.BeforeReadyActionSet != null && !responderExtension.BeforeReadyActionSet.IsEmpty)
            {
                RunningContext.Transact($"执行{runningContext.GetString(GetType())}的{runningContext.Kernel.Resource.GetPropertyString<ResponderExtension>(nameof(ResponderExtension.BeforeReadyActionSet))}：{responderExtension.GetDesigningDisplayName(runningContext)}。", trc =>
                {
                    responderExtension.BeforeReadyActionSet.Execute(trc, ExpressionContext);
                });
            }

            Logger.Start(String.Format("Responder {0} process request", responderExtension.Responder.Key), "ProcessRequest");
            try
            {
                ProcessRequest();
            }
            catch(Exception ex)
            {
                Logger.Error(ex);
            }
            finally
            {
                RunningContext = null;
                HttpContext = null;
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract void ProcessRequest();

        #endregion

        /// <summary>
        /// 读取Post提交的Json格式的内容，并反序列化为指定对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T DeserializeInput<T>()
        {
            return JsonUtil.Deserialize<T>(Kernel, JsonObject.Deserialize(ReadPostInput()).As<JsonDictionary>());
        }

        /// <summary>
        /// 读取Post提交的Json格式的内容
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T ReadPostJsonInput<T>() where T : JsonObject
        {
            return (T) JsonObject.Deserialize(ReadPostInput());
        }

        /// <summary>
        /// 读取Post提交的XML格式的内容
        /// </summary>
        /// <returns></returns>
        protected XmlDocument ReadPostXmlInput()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(ReadPostInput());
            return xmlDoc;
        }

        /// <summary>
        /// 读取Post提交的内容
        /// </summary>
        /// <returns></returns>
        protected string ReadPostInput()
        {
            return Encoding.UTF8.GetString(HttpContext.Request.ReadBody());
        }

        /// <summary>
        /// 启用ETag，并比较当前etag和请求的etag，如果相等，则返回304
        /// </summary>
        /// <param name="etag"></param>
        /// <returns></returns>
        protected bool EnableETag(string etag)
        {
            HttpResponse response = Response;

            // 启用缓存
            response.EnableCache(true);
            response.SetETag(etag);
            if (Request.GetETag() == etag)
            {
                Return304();
                return true;
            }

            return false;
        }

        /// <summary>
        /// 启用ETag，并比较当前etag和请求的etag，如果相等，则返回304
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="etag"></param>
        /// <returns></returns>
        protected static bool EnableETag(HttpContext httpContext, string etag)
        {
            HttpResponse response = httpContext.Response;

            // 启用缓存
            response.EnableCache(true);
            response.SetETag(etag);
            if (httpContext.Request.GetETag() == etag)
            {
                Return304(httpContext);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 停止
        /// </summary>
        protected void End()
        {
            Logger.Start("Response end", "Response");
            try
            {
                //HttpContext.CompleteRequest();
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="httpContext"></param>
        protected static void End(HttpContext httpContext)
        {
            Logger.Start("Response end", "Response");
            try
            {
                //httpContext.CompleteRequest();
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 准备输出纯文本类型的数据
        /// </summary>
        /// <param name="contentType"></param>
        /// <returns></returns>
        protected HttpResponse PrepareResponse(string contentType)
        {
            HttpResponse response = Response;
            response.Clear();
            response.ContentType = $"{contentType}; charset=utf-8";
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="css"></param>
        protected void ReturnCss(string css)
        {
            HttpResponse response = PrepareResponse("text/css");
            WriteFlushEnd(response, css ?? String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="javascript"></param>
        protected void ReturnJavascript(string javascript)
        {
            HttpResponse response = PrepareResponse("text/javascript");
            WriteFlushEnd(response, javascript ?? String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="html"></param>
        protected void ReturnHtml(string html)
        {
            HttpResponse response = PrepareResponse("text/html");
            response.Write(html ?? String.Empty);
            response.Flush();
            End();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xml"></param>
        protected void ReturnXml(string xml)
        {
            HttpResponse response = PrepareResponse("application/xml");
            WriteFlushEnd(response, xml ?? String.Empty);
        }

        #region JSON

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        protected void ReturnJson(JsonObject jsonObject)
        {
            HttpResponse response = PrepareResponse(CONTENT_TYPE_JSON);
            WriteFlushEnd(response, jsonObject == null ? String.Empty : jsonObject.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="statusDescription"></param>
        /// <param name="jsonObject"></param>
        protected void ReturnJson(int status, string statusDescription, JsonObject jsonObject)
        {
            Return(CONTENT_TYPE_JSON, status, statusDescription, jsonObject == null ? String.Empty : jsonObject.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonString"></param>
        protected void ReturnJson(string jsonString)
        {
            HttpResponse response = PrepareResponse(CONTENT_TYPE_JSON);
            WriteFlushEnd(response, jsonString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="statusDescription"></param>
        /// <param name="jsonString"></param>
        protected void ReturnJson(int status, string statusDescription, string jsonString)
        {
            Return(CONTENT_TYPE_JSON, status, statusDescription, jsonString);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public void Return204()
        {
            HttpResponse response = Response;
            response.Clear();
            response.StatusCode = 204;
            response.Flush();
            End();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        protected void ReturnPlain(string text)
        {
            HttpResponse response = PrepareResponse("text/plain");
            WriteFlushEnd(response, text ?? String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        protected void ReturnPlain(JsonObject jsonObject)
        {
            HttpResponse response = PrepareResponse("text/plain");
            WriteFlushEnd(response, jsonObject == null ? String.Empty : jsonObject.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="response"></param>
        /// <param name="text"></param>
        private void WriteFlushEnd(HttpResponse response, string text)
        {
            Logger.Start("Response write", "Response");
            try
            {
                response.Write(text);
            }
            finally
            {
                Logger.Stop();
            }

            Logger.Start("Response flush", "Response");
            try
            {
                response.Flush();
            }
            finally
            {
                Logger.Stop();
            }

            End();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        protected void ReturnError(string comment)
        {
            HttpResponse response = PrepareResponse("text/plain");
            response.Write(comment ?? String.Empty);
            response.Write(Environment.NewLine);
            response.Write(String.Format("TraceId: {0}", HttpContext.TraceId));
            response.Flush();
            End();
        }

        /// <summary>
        /// 返回304（内容没有修改）
        /// </summary>
        protected void Return304()
        {
            HttpResponse response = Response;
            response.Clear();
            response.StatusCode = 304;
            response.StatusDescription = "Not Modified";
            response.Flush();
            End();
        }

        /// <summary>
        /// 返回304（内容没有修改）
        /// </summary>
        /// <param name="httpContext"></param>
        protected static void Return304(HttpContext httpContext)
        {
            HttpResponse response = httpContext.Response;
            response.Clear();
            response.StatusCode = 304;
            response.StatusDescription = "Not Modified";
            response.Flush();
            End(httpContext);
        }

        /// <summary>
        /// 返回404错误（找不到资源）
        /// </summary>
        /// <param name="description"></param>
        protected void Return404(string description)
        {
            HttpResponse response = Response;
            response.Clear();
            response.StatusCode = 404;
            response.StatusDescription = description ?? String.Empty;
            response.Flush();
            End();
        }

        /// <summary>
        /// 返回404错误（找不到资源）
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="description"></param>
        protected static void Return404(HttpContext httpContext, string description)
        {
            HttpResponse response = httpContext.Response;
            response.Clear();
            response.StatusCode = 404;
            response.StatusDescription = description ?? String.Empty;
            response.Flush();
            End(httpContext);
        }

        /// <summary>
        /// 返回信息
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="statusCode"></param>
        /// <param name="statusDescription"></param>
        /// <param name="body"></param>
        protected void Return(string contentType, int statusCode, string statusDescription, string body)
        {
            HttpResponse response = PrepareResponse(contentType);
            response.Clear();
            response.StatusCode = statusCode;
            response.StatusDescription = statusDescription;
            response.Write(body);
            response.Flush();
            End();
        }

        /// <summary>
        /// 返回信息
        /// </summary>
        /// <param name="response"></param>
        /// <param name="contentType"></param>
        /// <param name="statusCode"></param>
        /// <param name="statusDescription"></param>
        /// <param name="body"></param>
        internal static void Return(HttpResponse response, string contentType, int statusCode, string statusDescription, string body)
        {
            response.Clear();
            response.ContentType = contentType;

            response.StatusCode = statusCode;
            response.StatusDescription = statusDescription;
            response.Write(body);
            response.Flush();
        }

        #region 脚本帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        protected void WriteEndResponseJs(string statement)
        {
            HttpResponse response = Response;
            response.Write("<!doctype html><html><head><script>");
            string minimumJavascript = WebResourceManager.GetInstance(Kernel).MinimumJavascript.InternalReadString(RunningContext);
            if (!string.IsNullOrEmpty(minimumJavascript))
            {
                response.Write(String.Format("var $Ea={{\"mdiPrefix\":\"{0}\"}};", JsUtil.Escape(MdiController.MDI_PREFIX)));
                response.Write("var Ea={};");
                response.Write(minimumJavascript);
            }
            response.Write(statement);
            response.Write("</script></head><body></body></html>");
            HttpContext.Cancel();
        }

        /// <summary>
        /// 采用javascript方式跳转，如非特殊情况，请尽量使用本方法跳转页面。
        /// </summary>
        /// <param name="url"></param>
        /// <remarks>
        /// <para>采用javascript方式跳转有两大好处：</para>
        /// <list type="">可以避免有些浏览器（如Chrome）采用303重定向导致页面所有资源的缓存失效的问题。</list>
        /// <list type="">可以避免路由器端口重定向导致303重定向失败的问题。</list>
        /// </remarks>
        public void WriteJsJump(string url)
        {
            string js = string.Concat("document.location='", JsUtil.Escape(url), "';");
            WriteEndResponseJs(js);
        }

        #endregion
    }
}
