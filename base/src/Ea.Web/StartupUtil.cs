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

using Ea.Authorization;
using Ea.Logging;
using Ea.Net;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal static class StartupUtil
    {
        #region 呈现无权限错误页面

        /// <summary>
        /// 呈现无权限错误页面
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="mold"></param>
        /// <param name="ex"></param>
        /// <param name="debug"></param>
        public static async Task RenderUnauthorizedExceptionAsync(HttpContext httpContext, ResponderMold mold, UnauthorizedException ex, bool debug)
        {
            if (mold.ExceptionResponseHandler != null)
            {
                mold.ExceptionResponseHandler.Process(httpContext.Response, mold, ex);
                return;
            }

            // 获取配置的无权限页面
            using (IRunningContext runningContext = Kernel.CreateRunningContext("处理无权限页面"))
            {
                ResponderMold unauthorizedMold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(Unauthorized));
                Responder unauthorizedResponder = unauthorizedMold.GetResponders(runningContext).First();
                var unauthorizedResponderExtension = unauthorizedResponder.GetExtension<UnauthorizedResponderExtension>(runningContext);
                if (unauthorizedResponderExtension.Enable)
                {
                    IHttpHandler httpHandler = unauthorizedResponder.CreateHandler(runningContext, httpContext.CspNonce);
                    httpContext.Items[Unauthorized.KEY] = ex;
                    if (httpHandler is IAsyncHttpHandler asyncHttpHandler)
                    {
                        await asyncHttpHandler.ProcessRequestAsync(runningContext, httpContext);
                    }
                    else
                    {
                        httpHandler.ProcessRequest(runningContext, httpContext);
                    }
                    return;
                }
            }

            string partialRequestClientId;
            bool hasPartialRequest = httpContext.Request.Query.TryGetString(WebUtil.QUERY_PARAM_PPCI, out partialRequestClientId);
            string pageTitle;
            try
            {
                using (IRunningContext runningContext = Kernel.CreateRunningContext())
                {
                    pageTitle = string.Format(Resources.TypeRes_Ea_Web_StartupUtil_Unauthorized_TitleMore, mold.GetDisplayName(runningContext.Kernel));
                }
            }
            catch
            {
                pageTitle = string.Format(Resources.TypeRes_Ea_Web_StartupUtil_Unauthorized_TitleMore, mold?.Type.FullName);
            }

            EncodingStringWriter textWriter = new EncodingStringWriter();
            HtmlWriter writer = new HtmlWriter(textWriter);

            if (!hasPartialRequest)
            {
                RenderHtmlBeign(writer, Resources.TypeRes_Ea_Web_StartupUtil_Unauthorized_Title);
            }

            RenderMainBeign(writer, httpContext.Request.UnrewritedUrl, partialRequestClientId, pageTitle);

            // 页头
            RenderMdiHead(writer, pageTitle);

            // 标题
            writer.RenderBeginTag(HtmlTag.H1);
            HttpUtil.HtmlEncode(pageTitle, writer);
            // </h1>
            writer.RenderEndTag();

            // 简介
            writer.AddAttribute(HtmlAttribute.Class, "brief");
            writer.RenderBeginTag(HtmlTag.P);
            HttpUtil.HtmlEncode(ex.Message, writer);
            writer.RenderEndTag();

            if (debug)
            {
                writer.AddAttribute(HtmlAttribute.Class, "exception");
                writer.RenderBeginTag(HtmlTag.Pre);
                HttpUtil.HtmlEncode(EaException.MessageAndStack(ex), writer);
                writer.RenderEndTag();
            }

            RenderMainEnd(writer);

            if (!hasPartialRequest)
            {
                RenderHtmlEnd(writer);
            }

            writer.Flush();
            httpContext.Response.Write(textWriter.ToString());
        }

        #endregion

        #region 呈现其它错误页面

        /// <summary>
        /// 呈现其它错误页面
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="mold"></param>
        /// <param name="ex"></param>
        /// <param name="debug"></param>
        /// <param name="kernelStatus"></param>
        /// <param name="kernelErrorType"></param>
        public static void RenderOtherException(HttpContext httpContext, ResponderMold mold, Exception ex, bool debug, KernelStatus kernelStatus, KernelErrorType kernelErrorType)
        {
            if (mold.ExceptionResponseHandler != null)
            {
                mold.ExceptionResponseHandler.Process(httpContext.Response, mold, ex);
                return;
            }

            string partialRequestClientId;
            bool hasPartialRequest = httpContext.Request.Query.TryGetString(WebUtil.QUERY_PARAM_PPCI, out partialRequestClientId);
            string pageTitle;
            try
            {
                using (IRunningContext runningContext = Kernel.CreateRunningContext())
                {
                    pageTitle = string.Format(Resources.TypeRes_Ea_Web_StartupUtil_OtherError_TitleMore, mold.GetDisplayName(runningContext.Kernel));
                }
            }
            catch
            {
                pageTitle = string.Format(Resources.TypeRes_Ea_Web_StartupUtil_OtherError_TitleMore, mold?.Type.FullName);
            }

            EncodingStringWriter textWriter = new EncodingStringWriter();
            HtmlWriter writer = new HtmlWriter(textWriter);

            if (!hasPartialRequest)
            {
                RenderHtmlBeign(writer, Resources.TypeRes_Ea_Web_StartupUtil_OtherError_Title);
            }

            RenderMainBeign(writer, httpContext.Request.UnrewritedUrl, partialRequestClientId, pageTitle);

            // 页头
            RenderMdiHead(writer, pageTitle);

            // 标题
            writer.RenderBeginTag(HtmlTag.H1);
            HttpUtil.HtmlEncode(pageTitle, writer);
            // </h1>
            writer.RenderEndTag();

            writer.AddAttribute(HtmlAttribute.Class, "brief");
            writer.RenderBeginTag(HtmlTag.P);
            HttpUtil.HtmlEncode(ex.Message, writer);
            writer.RenderEndTag();

            if (debug)
            {
                writer.AddAttribute(HtmlAttribute.Class, "exception");
                writer.RenderBeginTag(HtmlTag.Pre);
                HttpUtil.HtmlEncode(EaException.MessageAndStack(ex), writer);
                writer.RenderEndTag();
            }

            // 脚注
            writer.AddAttribute(HtmlAttribute.Class, "footnote");
            writer.RenderBeginTag(HtmlTag.P);
            writer.Write($"Trace Id：{LogContext.Current.TraceId}，Kernel Status：{kernelStatus}，Kernel Error：{kernelErrorType}");
            writer.RenderEndTag();

            RenderMainEnd(writer);

            if (!hasPartialRequest)
            {
                RenderHtmlEnd(writer);
            }

            writer.Flush();
            httpContext.Response.Write(textWriter.ToString());
        }

        #endregion

        #region 呈现致命错误页面

        /// <summary>
        /// 呈现致命错误页面
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="mold"></param>
        /// <param name="debug"></param>
        /// <param name="kernelErrorType"></param>
        public static void RenderFatalException(IRunningContext runningContext, HttpContext httpContext, ResponderMold mold, bool debug, KernelErrorType kernelErrorType)
        {
            HttpResponse response = httpContext.Response;
            if (mold.ExceptionResponseHandler != null)
            {
                mold.ExceptionResponseHandler.Process(response, mold, new KernelErrorException("Fatal error!", kernelErrorType));
                return;
            }

            string partialRequestClientId;
            bool hasPartialRequest = httpContext.Request.Query.TryGetString(WebUtil.QUERY_PARAM_PPCI, out partialRequestClientId);
            string pageTitle = "系统发生致命错误";

            EncodingStringWriter textWriter = new EncodingStringWriter();
            HtmlWriter writer = new HtmlWriter(textWriter);

            if (!hasPartialRequest)
            {
                RenderHtmlBeign(writer, pageTitle);
            }

            RenderMainBeign(writer, httpContext.Request.UnrewritedUrl, partialRequestClientId, pageTitle);

            // 页头
            RenderMdiHead(writer, pageTitle);

            // 标题
            writer.RenderBeginTag(HtmlTag.H1);
            writer.Write(pageTitle);
            // </h1>
            writer.RenderEndTag();

            if (Principal.Current.IsInRole(SystemRoles.Diagnosticians))
            {
                // 跳转至应用配置页面
                writer.AddAttribute(HtmlAttribute.Class, "brief");
                writer.RenderBeginTag(HtmlTag.P);
                HttpUtil.HtmlEncode($"正在跳转至『{runningContext.GetString(typeof(AppConfig))}』页面..", writer);
                writer.RenderEndTag();

                writer.RenderInbuiltScript(new JavascriptBuilder("setTimeout(function(){document.location=")
                    .String(UrlBuilder.Create<AppConfig>(runningContext.Kernel).ToAbsoluteUrl(runningContext, httpContext.Request)).Semicolon()
                    .Append("}, 3000);").ToString());
            }
            else
            {
                writer.AddAttribute(HtmlAttribute.Class, "brief");
                writer.RenderBeginTag(HtmlTag.P);
                HttpUtil.HtmlEncode(runningContext.Kernel.ErrorBrief, writer);
                writer.RenderEndTag();

                if (debug)
                {
                    writer.AddAttribute(HtmlAttribute.Class, "exception");
                    writer.RenderBeginTag(HtmlTag.Pre);
                    HttpUtil.HtmlEncode(runningContext.Kernel.ErrorDetail, writer);
                    writer.RenderEndTag();
                }
                else
                {
                    writer.AddAttribute(HtmlAttribute.Class, "exception");
                    writer.RenderBeginTag(HtmlTag.P);
                    HttpUtil.HtmlEncode("当前应用不可用，请联系技术人员解决！", writer);
                    writer.RenderEndTag();
                }
            }

            RenderMainEnd(writer);

            if (!hasPartialRequest)
            {
                RenderHtmlEnd(writer);
            }

            writer.Flush();
            response.Write(textWriter.ToString());
        }

        #endregion

        #region 工具类

        /// <summary>
        /// 加入内置的样式表
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="title"></param>
        private static void RenderHtmlBeign(HtmlWriter writer, string title)
        {
            writer.Write(@"<!DOCTYPE html>
<html><head><meta http-equiv=""content-type"" content=""text/html;charset=utf-8""><title>");
            HttpUtil.HtmlEncode(title, writer);
            writer.Write("</title>");
            writer.Write("</head><body>");
        }

        /// <summary>
        /// 加入主体开始
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="pageSrc"></param>
        /// <param name="partialRequestClientId"></param>
        /// <param name="pageTitle"></param>
        private static void RenderMainBeign(HtmlWriter writer, string pageSrc, string partialRequestClientId, string pageTitle)
        {
            writer.AddAttribute("ea-page", "error");
            writer.AddAttribute("ea-page-src", pageSrc);
            if (!string.IsNullOrEmpty(partialRequestClientId))
            {
                writer.AddAttribute(HtmlAttribute.Id, partialRequestClientId);
                writer.AddAttribute("ea-pppn", WebUtil.QUERY_PARAM_PPCI);
            }
            if (!string.IsNullOrEmpty(pageTitle))
            {
                writer.AddAttribute("ea-page-title", pageTitle);
            }
            writer.RenderBeginTag(HtmlTag.Main);
            RenderCss(writer);

            writer.AddAttribute(HtmlAttribute.Class, "container-fluid");
            writer.RenderBeginTag(HtmlTag.Div);
        }

        /// <summary>
        /// 加入页头
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="pageTitle"></param>
        private static void RenderMdiHead(HtmlWriter writer, string pageTitle)
        {
            // 
            writer.AddAttribute(HtmlAttribute.Class, "ea-mdipart-head");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "ea-mdihead mb-3");
            writer.RenderBeginTag(HtmlTag.Div);

            // title
            writer.AddAttribute(HtmlAttribute.Class, "title");
            writer.RenderBeginTag(HtmlTag.Div);
            if (!string.IsNullOrEmpty(pageTitle))
            {
                writer.RenderBeginTag(HtmlTag.H2);
                HttpUtil.HtmlDecode(pageTitle, writer);
                writer.RenderEndTag();
            }
            writer.RenderEndTag();

            // right
            writer.AddAttribute(HtmlAttribute.Class, "right");
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            writer.RenderEndTag();
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private static void RenderMainEnd(HtmlWriter writer)
        {
            // </div>
            writer.RenderEndTag();

            writer.RenderInbuiltScript("Ea.Pages.mdiPageLoad();", defer: false);

            // </main>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private static void RenderHtmlEnd(HtmlWriter writer)
        {
            writer.Write("</body></html>");
        }

        /// <summary>
        /// 加入内置的样式表
        /// </summary>
        /// <param name="writer"></param>
        private static void RenderCss(HtmlWriter writer)
        {
            writer.RenderBeginTag(HtmlTag.Style);
            writer.WriteLine(@"
body { margin:0;}
*, *::before, *::after {
    box-sizing: border-box;
}
.container-fluid {
    width: 80rem;
    padding: 0 3rem 3rem 3rem;
    margin-right: auto;
    margin-left: auto;
}
.ea-mdipart-head {
    margin-bottom: 1rem;
    padding: 0;
    background-color: white;
    min-height: 3rem;
}
.ea-mdihead {
    height: 3rem;
    background-color: #fff;
    display: flex;
    justify-content: space-between;
    margin-bottom: 0.5rem;
    position: fixed;
    width: calc(100vw - 0.75rem);
    left: 0;
    box-shadow: 10px 1px 20px 0 #f0f0f0;
    z-index: 2;
}
.ea-mdihead .title {
    padding:0.4rem 0 0 0.25rem;
    display:flex;
}
.ea-mdihead .title h2 {
    font-size:1.2rem;
    color: #333;
    line-height: 1;
    margin: 0.5rem 0 0 0.5rem;
}
    .ea-mdihead .title .ea-btn-back + h2 {
        margin-left: 0.25rem;
    }
.ea-mdihead .title small {
    margin-left:0.25rem;
    font-size:0.75rem;
    font-weight: normal;
    color: #999;
}
h1 {
    color: #211f1c;
    text-align: center;
    margin-bottom: 1.5rem;
}
.brief {
    color: #a5a091;
    text-align: center;
}
.exception{
    color: #a5a091!important;
    white-space: pre-wrap;
}
.footnote {
    color: #c5c0b1;
    text-align: right;
}
");
            writer.RenderEndTag();
        }

        #endregion
    }
}
