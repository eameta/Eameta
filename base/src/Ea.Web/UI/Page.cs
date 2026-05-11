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
using Ea.Text;
using Ea.Web.Responsive;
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
        const string JS_CHECKER = @"(function(){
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
 return ['$$Ea','$$Eam','$Ea','$Eam','Ea','jQuery'].every(name=>typeof window[name]!=='undefined');
}

function tryReloadIfBroken(){
 if(isResourcesLoaded()){
  sessionStorage.setItem(pageKey,'0');
  return;
 }

 if(reloadCount>=MAX_RELOAD_TIMES){
  console.warn('已达上限，停止重载。');
  return;
 }

 reloadCount++;
 console.error('检测到脚本加载错误，重载页面。');
 sessionStorage.setItem(pageKey,String(reloadCount));
 location.reload();
}

if(document.readyState==='loading'){
 window.addEventListener('DOMContentLoaded',()=>{setTimeout(tryReloadIfBroken,1000);});
}else{
 setTimeout(tryReloadIfBroken,1000);
}
})();";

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
            using (StreamWriter sw = new StreamWriter(context.Response.Body, EncodingWithoutBom.Utf8, leaveOpen: true))
            using (HtmlWriter writer = new HtmlWriter(sw, reloadPanelClientId))
            {
                RenderControl(writer);

                // 检测页面脚本加载是否正确（可能是浏览器缓存损坏，需要重新加载页面）
                if (string.IsNullOrEmpty(reloadPanelClientId))
                {
                    if (!InternalResponder.Mold.DisableJs)
                    {
                        // 最后放上单独的JS检查器，请确保页面资源加载完全
                        writer.RenderInbuiltScript(JS_CHECKER);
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