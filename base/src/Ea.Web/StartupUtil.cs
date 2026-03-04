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
        public static void RenderUnauthorizedException(HttpContext httpContext, ResponderMold mold, UnauthorizedException ex, bool debug)
        {
            if (mold.ExceptionResponseHandler != null)
            {
                mold.ExceptionResponseHandler.Process(httpContext.Response, mold, ex);
                return;
            }

            // 获取
            using (IRunningContext runningContext = Kernel.CreateRunningContext("处理无权限页面"))
            {
                ResponderMold unauthorizedMold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(Unauthorized));
                Responder unauthorizedResponder = unauthorizedMold.GetResponders(runningContext).First();
                var unauthorizedResponderExtension = unauthorizedResponder.GetExtension<UnauthorizedResponderExtension>(runningContext);
                if (unauthorizedResponderExtension.Enable)
                {
                    IHttpHandler httpHandler = unauthorizedResponder.CreateHandler(runningContext);
                    httpContext.Items[Unauthorized.KEY] = ex;
                    httpHandler.ProcessRequest(runningContext, httpContext);
                    return;
                }
            }

            string partialRequestClientId;
            bool hasPartialRequest = httpContext.Request.Query.TryGetString(WebUtil.QUERY_PARAM_PPCI, out partialRequestClientId);

            EncodingStringWriter textWriter = new EncodingStringWriter();
            HtmlWriter writer = new HtmlWriter(textWriter);

            if (!hasPartialRequest)
            {
                RenderHtmlBeign(writer, Resources.TypeRes_Ea_Web_StartupUtil_Unauthorized_Title);
            }

            RenderMainBeign(writer, partialRequestClientId);

            // 标题
            writer.RenderBeginTag(HtmlTag.H1);
            try
            {
                using(IRunningContext runningContext = Kernel.CreateRunningContext())
                {
                    writer.Write(string.Format(Resources.TypeRes_Ea_Web_StartupUtil_Unauthorized_TitleMore, mold.GetDisplayName(runningContext.Kernel)));
                }
            }
            catch
            {
                writer.Write(string.Format(Resources.TypeRes_Ea_Web_StartupUtil_Unauthorized_TitleMore, mold?.Type.FullName));
            }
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

            EncodingStringWriter textWriter = new EncodingStringWriter();
            HtmlWriter writer = new HtmlWriter(textWriter);

            if (!hasPartialRequest)
            {
                RenderHtmlBeign(writer, Resources.TypeRes_Ea_Web_StartupUtil_OtherError_Title);
            }

            RenderMainBeign(writer, partialRequestClientId);

            writer.RenderBeginTag(HtmlTag.H1);
            try
            {
                using (IRunningContext runningContext = Kernel.CreateRunningContext())
                {
                    writer.Write(string.Format(Resources.TypeRes_Ea_Web_StartupUtil_OtherError_TitleMore, mold.GetDisplayName(runningContext.Kernel)));
                }
            }
            catch
            {
                writer.Write(string.Format(Resources.TypeRes_Ea_Web_StartupUtil_OtherError_TitleMore, mold?.Type.FullName));
            }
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

            EncodingStringWriter textWriter = new EncodingStringWriter();
            HtmlWriter writer = new HtmlWriter(textWriter);

            if (!hasPartialRequest)
            {
                RenderHtmlBeign(writer, "系统发生致命错误");
            }

            RenderMainBeign(writer, partialRequestClientId);

            writer.RenderBeginTag(HtmlTag.H1);
            writer.Write("系统发生致命错误");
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
        /// <param name="partialRequestClientId"></param>
        private static void RenderMainBeign(HtmlWriter writer, string partialRequestClientId)
        {
            if (!string.IsNullOrEmpty(partialRequestClientId))
            {
                writer.AddAttribute(HtmlAttribute.Id, partialRequestClientId);
            }
            writer.RenderBeginTag(HtmlTag.Main);
            RenderCss(writer);

            writer.AddAttribute(HtmlAttribute.Class, "container");
            writer.RenderBeginTag(HtmlTag.Div);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private static void RenderMainEnd(HtmlWriter writer)
        {
            // </div>
            writer.RenderEndTag();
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
*, *::before, *::after {
    box-sizing: border-box;
}
.container {
    width: 80rem;
    padding: 3rem;
    margin-right: auto;
    margin-left: auto;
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
