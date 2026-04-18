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
using Ea.Acting;
using Ea.Data;
using Ea.Globalization;
using Ea.Web.Responsive;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页面型控件基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractPageControl<T> : AbstractPageControl where T : ResponderExtension
    {
        private T responderExtension;

        /// <summary>
        /// 获取响应者扩展
        /// </summary>
        public T GetResponderExtension()
        {
            return responderExtension ??= (T) Responder.GetExtension(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            responderExtension = (T) Responder.GetExtension(runningContext);
        }
    }

    /// <summary>
    /// 页面型控件基类
    /// </summary>
    public abstract class AbstractPageControl : Control, INamingContainer
    {
        /// <summary>
        /// 页面型控件基类
        /// </summary>
        protected AbstractPageControl() : base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 页面型控件基类
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractPageControl(DataResourceCreatingType dataResourceCreatingType)
            : base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(new ActSequence());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ActSequence>(String.Empty, new PlainMultilingualText("动作收集容器"));
        }

        /// <summary>
        /// 呈现前处理
        /// </summary>
        protected internal override void PreRender()
        {
            try
            {
                base.PreRender();

                // 确保页面的子控件已被创建。
                // 特别是自定义布局的页面，页面本身就是布局的根控件，
                // 在加载自定义布局时，同时会加载根控件（页面）的属性值，所以必须确保页面的属性值已被加载。
                // 凡是有加载布局行为的控件，都应该在使用任何布局属性以及子控件前，确保布局已被加载。
                EnsureChildControls();
            }
            finally
            {
                // 尽量确保页面标题及路径栈正常
                PageTitle = Responder.GetPageTitle(RunningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);

            // 分开处理，是因为PageTitle可能是在PreRender之后才会确定
            if (!Responder.Mold.DisableJs)
            {
                switch (Responder.Mold.PageType)
                {
                    case PageType.Mdi:
                        ProcessMdiAfter();
                        break;

                    default:
                        ProcessOtherAfter();
                        break;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ProcessMdiAfter()
        {
            JavascriptBuilder afterJs = new JavascriptBuilder()
                .Append("let p=Ea.Pages;");

            // 注册历史页
            if (QueryString.TryGetString(WebUtil.QUERY_PARAM_HISTORIES, out string historisDecoded))
            {
                (string Src, string Title)[] histories = WebUtil.DecodeHistories(historisDecoded);
                foreach(var history in histories)
                {
                    afterJs.Append("p.addHistory(").String(history.Src)
                        .CommaString(history.Title).Append(");");
                }
            }

            afterJs.Append("p.mdiPageLoad();");
            if (IsPostBack)
            {
                RegisterFormData(afterJs);
            }
            else
            {
                // 非回发时，处理控件聚焦
                if (typeof(WebFormResponderExtension).IsAssignableFrom(Responder.Mold.ExtensionType))
                {
                    WebFormResponderExtension wfre = (WebFormResponderExtension)Responder.GetExtension(RunningContext);
                    if (wfre.FocusOrdinal != 0)
                    {
                        afterJs.Append("Ea.UI.Focus.focusTo(").Int32(wfre.FocusOrdinal).Append(");");
                    }
                }
            }
            Script.RegisterAfterJs(afterJs);
        }

        /// <summary>
        /// 注册Form数据，用于页面回退时恢复现场
        /// </summary>
        /// <param name="jsBuilder"></param>
        private void RegisterFormData(JavascriptBuilder jsBuilder)
        {
            bool hasData = false;
            foreach(string key in Form.AllKeys)
            {
                if (key == HtmlForm.EVENT_INPUT_NAME)
                {
                    continue;
                }

                if (!hasData)
                {
                    jsBuilder.Append("p");
                    hasData = true;
                }

                string escapedKey = JsUtil.Escape(key);
                foreach(string value in Form.GetValues(key))
                {
                    if (string.IsNullOrEmpty(value))
                    {
                        continue;
                    }
                    jsBuilder.Append(".form(").String(escapedKey).CommaString(value).Append(")");
                }
            }
            if (hasData)
            {
                jsBuilder.Append(";");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ProcessOtherAfter()
        {
            JavascriptBuilder afterJs = new JavascriptBuilder()
                .Append("try{let p=Ea.Pages;");
            afterJs.Append("p.pageLoad();");
            afterJs.Append("}catch(e){console.error('PageControl load error:', e);}");
            Script.RegisterAfterJs(afterJs);
        }

        #region 静态工具方法

        /// <summary>
        /// 创建MDI页面的页头
        /// </summary>
        /// <param name="container"></param>
        /// <param name="cssName"></param>
        /// <returns></returns>
        protected static MdiHead CreateHead(ControlCollection container, MdiHeadCssName cssName)
        {
            return CreateHead(container, cssName, true);
        }

        /// <summary>
        /// 创建MDI页面的页头
        /// </summary>
        /// <param name="container"></param>
        /// <param name="cssName"></param>
        /// <param name="marginBottom"></param>
        /// <returns></returns>
        protected static MdiHead CreateHead(ControlCollection container, MdiHeadCssName cssName, bool marginBottom)
        {
            HtmlDiv headDiv = new HtmlDiv();
            container.Add(headDiv);
            headDiv.CssName.Add(MdiPartCssName.Head);

            MdiHead head = new MdiHead();
            headDiv.Controls.Add(head);
            head.CssName.Add(cssName);
            if (marginBottom)
            {
                head.CssName.Add(SpacingCssName.MB3);
            }
            return head;
        }

        /// <summary>
        /// 创建MDI页面的页头
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        protected static MdiHead CreateMdiHead(ControlCollection container)
        {
            MdiHead head = new MdiHead();
            container.Add(head);
            head.CssName.Add(MdiHeadCssName.Default);
            return head;
        }

        /// <summary>
        /// 创建MDI页面的页头
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        protected static HtmlDiv CreateHeadPart(ControlCollection container)
        {
            HtmlDiv headPart = new HtmlDiv();
            container.Add(headPart);
            headPart.CssName.Add(MdiPartCssName.Head);
            return headPart;
        }

        /// <summary>
        /// 创建MDI页面的查询区
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        protected static HtmlDiv CreateQueryPart(ControlCollection container)
        {
            HtmlDiv queryPart = new HtmlDiv();
            container.Add(queryPart);
            queryPart.CssName.Add(MdiPartCssName.Query);
            return queryPart;
        }

        /// <summary>
        /// 创建页面主体
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        protected static HtmlDiv CreateBody(ControlCollection container)
        {
            HtmlDiv div = new HtmlDiv();
            container.Add(div);
            div.CssName.Add(MdiPartCssName.Body);
            return div;
        }

        /// <summary>
        /// 创建MDI页面的页脚
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        protected static ButtonsBar CreateFoot(ControlCollection container)
        {
            return CreateFoot(container, ButtonsBarCssName.Bottom);
        }

        /// <summary>
        /// 创建MDI页面的页脚
        /// </summary>
        /// <param name="container"></param>
        /// <param name="cssName"></param>
        /// <returns></returns>
        protected static ButtonsBar CreateFoot(ControlCollection container, ButtonsBarCssName cssName)
        {
            HtmlDiv footPart = new HtmlDiv();
            container.Add(footPart);
            footPart.CssName.Add(MdiPartCssName.Foot);

            ButtonsBar foot = new ButtonsBar();
            footPart.Controls.Add(foot);
            foot.AddCss(ButtonsBarCssName.Base, cssName);
            return foot;
        }

        #endregion
    }
}