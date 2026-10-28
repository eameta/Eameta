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
using Ea.Data;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Mold;
using Ea.Web.Resource;
using Ea.Web.Responsive;
using System.Reflection;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractAsyncHttpHandler: AbstractBaseHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        #region 执行方法（异步）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        internal async Task InternalProcessRequestAsync(IRunningContext runningContext, HttpContext httpContext)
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
                await ProcessRequestAsync();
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
        protected abstract Task ProcessRequestAsync();

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        protected async Task ReturnJson(JsonNode jsonObject)
        {
            HttpResponse response = PrepareResponse(CONTENT_TYPE_JSON);
            await WriteFlushEnd(response, jsonObject == null ? String.Empty : jsonObject.ToJsonString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="css"></param>
        protected async Task ReturnCss(string css)
        {
            HttpResponse response = PrepareResponse("text/css");
            await WriteFlushEnd(response, css ?? String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="javascript"></param>
        protected async Task ReturnJavascript(string javascript)
        {
            HttpResponse response = PrepareResponse("text/javascript");
            await WriteFlushEnd(response, javascript ?? String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="html"></param>
        protected async Task ReturnHtml(string html)
        {
            HttpResponse response = PrepareResponse("text/html");
            await WriteFlushEnd(response, html ?? String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="response"></param>
        /// <param name="text"></param>
        private static async Task WriteFlushEnd(HttpResponse response, string text)
        {
            Logger.Start("Response write", "Response");
            try
            {
                await response.AsyncBody.WriteAsync(Encoding.UTF8.GetBytes(text));
            }
            finally
            {
                Logger.Stop();
            }

            Logger.Start("Response flush", "Response");
            try
            {
                await response.AsyncBody.FlushAsync();
            }
            finally
            {
                Logger.Stop();
            }
        }
    }
}
