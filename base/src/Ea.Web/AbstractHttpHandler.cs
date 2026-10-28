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
using System.IO;
using System.Text;
using System.Xml;
using Ea.Json;
using Ea.Web.Mold;
using Ea.Web.Resource;
using Ea.Web.Responsive;
using System.Reflection;
using Ea.Net;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractHttpHandler: AbstractBaseHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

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
            catch (Exception ex)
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
            WriteFlushEnd(response, html ?? String.Empty);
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
        protected void ReturnJson(JsonNode jsonObject)
        {
            HttpResponse response = PrepareResponse(CONTENT_TYPE_JSON);
            WriteFlushEnd(response, jsonObject == null ? String.Empty : jsonObject.ToJsonString());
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
        /// <param name="jsonObject"></param>
        protected void ReturnJson(HttpStatus status, JsonNode jsonObject)
        {
            Return(CONTENT_TYPE_JSON, status, jsonObject == null ? String.Empty : jsonObject.ToJsonString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="jsonString"></param>
        protected void ReturnJson(int status, string jsonString)
        {
            Return(CONTENT_TYPE_JSON, status, jsonString);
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
        protected void ReturnPlain(JsonNode jsonObject)
        {
            HttpResponse response = PrepareResponse("text/plain");
            WriteFlushEnd(response, jsonObject == null ? String.Empty : jsonObject.ToJsonString());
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
        /// 返回信息
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="status"></param>
        /// <param name="body"></param>
        protected void Return(string contentType, HttpStatus status, string body)
        {
            HttpResponse response = PrepareResponse(contentType);
            response.Clear();
            response.StatusCode = (int)status;
            response.Write(body);
            response.Flush();
            End();
        }

        /// <summary>
        /// 返回信息
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="statusCode"></param>
        /// <param name="body"></param>
        protected void Return(string contentType, int statusCode, string body)
        {
            HttpResponse response = PrepareResponse(contentType);
            response.Clear();
            response.StatusCode = statusCode;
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
