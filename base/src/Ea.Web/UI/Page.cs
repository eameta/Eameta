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

using Ea.Api;
using Ea.Authorization;
using Ea.FileStoring;
using Ea.Text;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class Page : Control, INamingContainer, IAsyncHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// JSCSS_CHECKER_MIN的非压缩版本
        /// </summary>
        const string JSCSS_CHECKER = @"(function(){
function getUrlKey(){
    const str=location.pathname+location.search;
    let hash=0;
    for(let i=0;i<str.length;i++){
        const char=str.charCodeAt(i);
        hash=(hash<<5)-hash+char;
        hash=hash&hash;
    }
    return 'reloadCount_'+hash.toString(36);
}

const pageKey=getUrlKey();
let reloadCount=parseInt(sessionStorage.getItem(pageKey)||'0',10);
const MAX_RELOAD_TIMES=2;

function isResourcesLoaded(){
    const jsLoaded = ['$$Ea','$$Eam','$Ea','$Eam','Ea','jQuery'].every(name=>typeof window[name]!=='undefined');
    if (!jsLoaded) return false;

    const testEl = document.getElementById('ea-css-checker20260730');
    if (!testEl) {
        // 若元素缺失，视为正常（避免误报），也可根据业务抛异常
        return true;
    }
    const computedColor = window.getComputedStyle(testEl).color;
    // 注意：getComputedStyle 返回 rgb 格式，对应 #ff00ff => rgb(255, 0, 255)
    return computedColor === 'rgb(255, 0, 255)';
}

function tryReloadIfBroken(){
    if(isResourcesLoaded()){
        sessionStorage.setItem(pageKey,'0');
        return;
    }

    if(reloadCount>=MAX_RELOAD_TIMES){
        console.warn('数穷乃止。');
        return;
    }

    reloadCount++;
    console.error('脚本有失，复载之。');
    sessionStorage.setItem(pageKey,String(reloadCount));
    location.reload();
}

if(document.readyState==='loading'){
    window.addEventListener('DOMContentLoaded',()=>{setTimeout(tryReloadIfBroken,1000);});
}else{
    setTimeout(tryReloadIfBroken,1000);
}

})();";
        /// <summary>
        /// 采用https://www.htool.com/dev/js.html的Terset压缩
        /// </summary>
        const string JSCSS_CHECKER_MIN = "!function(){const e=function(){const e=location.pathname+location.search;let t=0;for(let o=0;o<e.length;o++){t=(t<<5)-t+e.charCodeAt(o),t|=0}return\"reloadCount_\"+t.toString(36)}();let t=parseInt(sessionStorage.getItem(e)||\"0\",10);function o(){!function(){if(![\"$$Ea\",\"$$Eam\",\"$Ea\",\"$Eam\",\"Ea\",\"jQuery\"].every((e=>void 0!==window[e])))return!1;const e=document.getElementById(\"ea-css-checker20260730\");return!e||\"rgb(255, 0, 255)\"===window.getComputedStyle(e).color}()?t>=2?console.warn(\"数穷乃止。\"):(t++,console.error(\"脚本有失，复载之。\"),sessionStorage.setItem(e,String(t)),location.reload()):sessionStorage.setItem(e,\"0\")}\"loading\"===document.readyState?window.addEventListener(\"DOMContentLoaded\",(()=>{setTimeout(o,1e3)})):setTimeout(o,1e3)}();";

        private string title;
        private NameValueCollection headMetaItems = new NameValueCollection();
        private bool isPostBack;
        // 是否正在回发事件（此时暂不锁定数据上下文）
        private bool isRaisingPostBackEvent;
        private IRunningContext _runningContext;
        private HttpContext httpContext;
        private Responder responder;
        private ControlExceptionManager exceptionManager;
        private ControlValidatingExceptionManager validatingExceptionManager;
        // 模态窗口标志
        private bool? modalFlag;

        /// <summary>
        /// 标题
        /// </summary>
        public string Title
        {
            get { return title ?? InternalResponder.GetPageTitle(RunningContext); }
            set { title = value; }
        }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public NameValueCollection HeadMetaItems
        {
            get => headMetaItems;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Comb Nonce
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public new bool IsPostBack
        {
            get { return isPostBack; }
        }

        /// <summary>
        /// 当前页面是否为模态窗口页面
        /// </summary>
        internal bool InternalModalFlag
        {
            get { return (modalFlag ??= GetModalFlag()).Value; }
        }

        /// <summary>
        /// 当前页面是否为模态窗口页面
        /// </summary>
        /// <returns></returns>
        private bool? GetModalFlag()
        {
            if (httpContext == null)
            {
                return false;
            }

            bool flag;
            return httpContext.Request.Query.TryGet(SYS_PARAM_MODAL_FLAG, out flag) && flag;
        }

        /// <summary>
        /// 
        /// </summary>
        internal IRunningContext InternalRunningContext
        {
            get
            {
                if (_runningContext == null)
                {
                    // 响应者中创建页面但正式执行之前使用
                    // 此时需要加载可设计布局等等，需要运行上下文的支持
                    if (designingRunningContext != null)
                    {
                        return designingRunningContext;
                    }

                    StackTrace stackTrace = new StackTrace(true);
                    Logger.Error(Util.Log(stackTrace, string.Empty, true));
                    throw new EaException("RunningContext is unsetted.");
                }
                return _runningContext;
            }
        }

        #region 数据岛

        /// <summary>
        /// 
        /// </summary>
        internal IDataIsland InternalDataIsland
        {
            get { return InternalRunningContext.GetDataIsland(); }
        }

        #endregion

        /// <summary>
        /// 当前响应者
        /// </summary>
        internal Responder InternalResponder
        {
            get { return responder; }
            set { responder = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override HttpContext HttpContext
        {
            get { return httpContext; }
        }

        /// <summary>
        /// 母板占位控件
        /// </summary>
        public MasterPagePlaceHolder MasterPagePlaceHolder
        {
            get;
            internal set;
        }

        /// <summary>
        /// 是否正在处理回发事件（此时暂不锁定数据上下文）
        /// </summary>
        internal bool IsRaisingPostBackEvent
        {
            get { return isRaisingPostBackEvent; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal ControlExceptionManager InternalExceptionManager
        {
            get { return exceptionManager ??= new ControlExceptionManager(); }
        }

        /// <summary>
        /// 
        /// </summary>
        internal ControlValidatingExceptionManager InternalValidatingExceptionManager
        {
            get { return validatingExceptionManager ??= new ControlValidatingExceptionManager(); }
        }

        #region IHttpHandler 成员

        /// <summary>
        /// 
        /// </summary>
        bool IHttpHandler.IsReusable
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        async Task IAsyncHttpHandler.ProcessRequestAsync(IRunningContext runningContext, HttpContext httpContext)
        {
            Logger.Start($"{httpContext.Raw.Request.Method} {httpContext.Raw.Request.Path}", "Page");
            try
            {
                _runningContext = runningContext;
                Principal.SetCurrent(httpContext.User);
                await ProcessRequest(httpContext);
            }
            catch (ThreadAbortException)
            {
            }
            finally
            {
                _runningContext = null;
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        private async Task ProcessRequest(HttpContext context)
        {
            httpContext = HttpContext.Current;

            HttpRequest request = httpContext.Request;
            
            isPostBack = request.HasForm && request.RawForm.Count > 0;
            ResponderExtension responderExtension = InternalResponder.GetExtension(RunningContext);

            // 执行响应者上的流程
            if (responderExtension.BeforeReadyActionSet != null && !responderExtension.BeforeReadyActionSet.IsEmpty)
            {
                ExpressionContext expressionContext = CreateExpressionContext();
                RunningContext.Transact($"执行{GetString(GetType())}的{GetPropertyString<ResponderExtension>(nameof(ResponderExtension.BeforeReadyActionSet))}：{responderExtension.GetDesigningDisplayName(RunningContext)}。", trc => {
                    responderExtension.BeforeReadyActionSet.Execute(trc, expressionContext);
                });
            }

            // 控件生命期阶段（共4步）：
            // [回发处理、]预备、呈现前(含数据绑定事件)、呈现
            // 回发处理步骤仅在回发情况下有效。

            // 恢复创建出所有回发数据的控件并触发回发事件
            if (isPostBack)
            {
                // 检查CSRF
                if (!CsrfToken.Check(RunningContext, Form.NullableGetString(HtmlForm.CSRF_INPUT_NAME)))
                {
                    if (Request.Raw.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        HttpContext.WriteEndJson(ApiReturn.BuildJsonError("安全验证失败，请刷新页面后重试"),
                            403);
                        return;
                    }
                    else
                    {
                        HttpContext.WriteEndHtml(ApiReturn.BuildHtmlError("安全验证失败，请刷新页面后重试"),
                            403);
                        return;
                    }
                }

                Logger.Start("ResumeFormControlAndRaisePostBackEvent", "PostBackProcess");
                try
                {
                    await ResumeFormControlAndRaisePostBackEvent(request);
                }
                finally
                {
                    Logger.Stop();
                }
            }

            // 递归进行预备处理，不能使用数据上下文
            // 可以提前处理非上下文数据对控件的控制，比如：标签控件根据回发数据来确定当前显示标签，并可忽略其它不呈现的标签
            ReadyRecursiveInternal();

            // 递归进行呈现前处理，可以使用数据上下文
            PreRenderRecursiveInternal();

            // 递归进行呈现处理，可以使用数据上下文
            string reloadPanelClientId = httpContext.Request.Query.NullableGetString(WebUtil.QUERY_PARAM_PPCI);

            // 页面级局部刷新时，把页面标题放在响应首部（标题行 + 空行分隔，类似HTTP协议），供前端更新浏览器标题
            // 已取消时（如已输出JSON动作）不再输出，避免破坏JSON响应
            if (!string.IsNullOrEmpty(reloadPanelClientId)
                && httpContext.Request.Query.NullableGetString(WebUtil.QUERY_PARAM_PAGE_LEVEL) == "1"
                && !httpContext.IsCancellationRequested)
            {
                context.Response.Write(WebUtil.BuildPartialTitleLine(Title));
            }

            using (StreamWriter sw = new StreamWriter(context.Response.Body, EncodingWithoutBom.Utf8, leaveOpen: true))
            using (HtmlWriter writer = new HtmlWriter(sw, reloadPanelClientId, Nonce))
            {
                RenderControl(writer);

                // 检测页面脚本和CSS加载是否正确（可能是浏览器缓存损坏，需要重新加载页面）
                if (string.IsNullOrEmpty(reloadPanelClientId))
                {
                    if (!InternalResponder.Mold.DisableJs)
                    {
                        // 增加测试块层用于检查CSS加载情况
                        writer.AddAttribute(HtmlAttribute.Id, "ea-css-checker20260730");
                        writer.RenderBeginTag(HtmlTag.Div);
                        writer.RenderEndTag();
                        // 最后放上单独的JS+CSS检查器，请确保页面资源加载完全
                        writer.RenderInbuiltScript(JSCSS_CHECKER_MIN);
                    }
                }
                writer.Flush();
            }

            if (string.IsNullOrEmpty(reloadPanelClientId))
            {
                // 完整渲染时，按html响应
                context.Response.ContentType = "text/html; charset=utf-8";
            }
            else
            {
                // 部分渲染时，按简单文本响应
                context.Response.ContentType = "text/plain; charset=utf-8";
            }
        }

        #region 恢复创建出所有回发数据的控件并触发回发事件

        /// <summary>
        /// 恢复创建出所有回发数据的控件并触发回发事件
        /// </summary>
        /// <param name="httpRequest"></param>
        private async Task ResumeFormControlAndRaisePostBackEvent(HttpRequest httpRequest)
        {
            string eventString = null;

            try
            {
                Logger.Start("ResumeFormControl", "PostBackProcess");

                // 先尝试恢复每一个回发了值的控件
                foreach (string key in httpRequest.Form.AllKeys)
                {
                    if (HtmlForm.EVENT_INPUT_NAME == key)
                    {
                        eventString = httpRequest.Form.GetString(key);
                        continue;
                    }

                    FindControl(key);
                }
            }
            finally
            {
                Logger.Stop();
            }

            // 分析出回发事件的控件及参数，并触发事件
            if (String.IsNullOrEmpty(eventString))
            {
                return;
            }

            int separatorPosition = eventString.LastIndexOf('@');
            if (separatorPosition < 0)
            {
                return;
            }

            try
            {
                Logger.Start("RaisePostBackEvent", "PostBackProcess");

                string eventUniqueId = eventString.Substring(separatorPosition + 1);
                string eventArgument = separatorPosition > 0 ? eventString.Substring(0, separatorPosition) : null;
                Control eventControl = FindControl(eventUniqueId);
                IPostBackEventHandler handler = eventControl as IPostBackEventHandler;
                if (handler != null)
                {
                    // 在事件回发中可能会用到数据上下文，所以特别进行解锁
                    isRaisingPostBackEvent = true;
                    try
                    {
                        await handler.RaisePostBackEvent(eventArgument);
                    }
                    finally
                    {
                        isRaisingPostBackEvent = false;
                    }
                }
            }
            finally
            {
                Logger.Stop();
            }
        }

        #endregion

        #endregion
    }
}