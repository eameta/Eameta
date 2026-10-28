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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页签面板
    /// </summary>
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [Children(typeof(TabPage), false)]
    [XmlSerializable(IgnoreProperties = new string[] { nameof(IsShowClientId) })]
    [GuidAttribute("bfd77403-d9bb-4ff5-b3cf-feaf15e32d32")] //0374d7bfbbd9f54fb3cffeaf15e32d32
    public class TabControl : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string BASE_CSS_NAME = "ea-tab-control";

        const string JS = @"(function(rootId, inputName){
$('#' + rootId + ' > .nav-tabs > .nav-item > .nav-link').on('shown.bs.tab', function (e) {
  const input = $(""input[name='"" + inputName + ""']""), pageName = $(e.target).attr('ea-tabpage-index');
  input.val(pageName);
  Ea.Pages.form(inputName, pageName);
});
})";

        private string currentActivePageName;
        private string currentActivePageNameUniqueId;
        private DesigningTabPageIndividuality designingIndividuality;
        private bool designingIndividualityInitialized;

        /// <summary>
        /// 标签面板
        /// </summary>
        public TabControl()
            : base(HtmlTag.Div)
        {
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected string CurrentActivePageNameUniqueId
        {
            get { return currentActivePageNameUniqueId ??= JoinUniqueId(UniqueId, "active"); }
        }

        /// <summary>
        /// 初始激活标签名称
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(TabPage))]
        [XmlIgnoreValue("")]
        public string InitialActivePageName
        {
            get;
            set;
        }

        /// <summary>
        /// 初始激活标签
        /// </summary>
        [XmlIgnore]
        public TabPage InitialActivePage
        {
            get;
            set;
        }

        /// <summary>
        /// 当前激活标签名称
        /// </summary>
        protected string CurrentActivePageName
        {
            get { return currentActivePageName ??= GetCurrentActivePageName(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetCurrentActivePageName()
        {
            if (IsDesigningControl)
            {
                return string.IsNullOrEmpty(DesigningActivePageIndex) ? string.Empty : DesigningActivePageIndex;
            }

            if (IsPostBack)
            {
                string pageName;
                if (Form.TryGet(CurrentActivePageNameUniqueId, out pageName))
                {
                    return pageName;
                }
            }

            return InitialActivePage != null ? InitialActivePage.PageIndex : (InitialActivePageName ?? String.Empty);
        }

        /// <summary>
        /// 当前激活标签索引（设计时）
        /// <para>仅作为个人设计信息：值来自个人习惯，且不写入元数据，切换标签不会导致元数据发生变化</para>
        /// </summary>
        [IndividualityProperty]
        [XmlIgnoreDynamic(typeof(IndividualityPropertyIgnorePredict))]
        [PropertyDesigner(DataType2 = typeof(TabPage))]
        public string DesigningActivePageIndex
        {
            get { return DesigningIndividuality?.ActivePageIndex ?? string.Empty; }
            set
            {
                // 本方法会被元数据反序列化和属性提交调用，此处一概不落地：
                // 个人设计信息只经 DesigningTabPageActiveIndexSet 接口保存，以保证元数据不发生变化
            }
        }

        /// <summary>
        /// 个人设计信息（设计时高亮标签）
        /// </summary>
        private DesigningTabPageIndividuality DesigningIndividuality
        {
            get
            {
                if (!designingIndividualityInitialized && IsDesigningControl && DesignIdIsAssigned && HasRunningContext() && ParentModel != null)
                {
                    designingIndividualityInitialized = true;
                    DesigningTabPageIndividuality.TryGet(RunningContext, this, out designingIndividuality);
                }
                return designingIndividuality;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void ReadyOnDesigning()
        {
            base.ReadyOnDesigning();

            int pageCount = Controls.Count;
            if (pageCount == 0)
            {
                return;
            }

            for (int i = 0; i < pageCount; i++)
            {
                TabPage tabPage = (TabPage)Controls[i];
                string tabPageIndex = tabPage.PageIndex;
                bool isActive = IsActivePage(CurrentActivePageName, tabPageIndex, i);
                if (!isActive)
                {
                    // 设计时不呈现隐藏标签（隐藏控件无法计算大小位置，会干扰正常设计）
                    SetVisible(false, tabPage.Content);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append(JS).Append("(").String(ClientId).CommaString(CurrentActivePageNameUniqueId).Append(");");
            Script.RegisterAfterJs(jsBuilder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="currentPageIndex"></param>
        /// <param name="pageIndexString"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private static bool IsActivePage(string currentPageIndex, string pageIndexString, int pageIndex)
        {
            if (currentPageIndex == pageIndexString)
            {
                return true;
            }
            return (String.IsNullOrEmpty(currentPageIndex) && pageIndex == 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string ExecuteCssName()
        {
            return CssUtil.JoinName(BASE_CSS_NAME, base.ExecuteCssName());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            int pageCount = Controls.Count;
            if (pageCount == 0)
            {
                return;
            }

            writer.AddAttribute(HtmlAttribute.Class, "nav nav-tabs");
            writer.RenderBeginTag(HtmlTag.Ul);
            for (int i = 0; i < pageCount; i++)
            {
                TabPage tabPage = (TabPage)Controls[i];
                string tabPageIndex = tabPage.PageIndex;
                string navItemCss = tabPage.ExecuteHeadItemCssName();

                writer.AddAttribute(HtmlAttribute.Class, "nav-item " + navItemCss);
                writer.RenderBeginTag(HtmlTag.Li);

                string navLinkCss = tabPage.ExecuteHeadLinkCssName();
                if (IsActivePage(CurrentActivePageName, tabPageIndex, i))
                {
                    writer.AddAttribute(HtmlAttribute.Class, "nav-link active " + navLinkCss);
                }
                else
                {
                    writer.AddAttribute(HtmlAttribute.Class, "nav-link " + navLinkCss);
                }
                if (!IsDesigningControl)
                {
                    // 设计时不提供点击切换
                    writer.AddAttribute(HtmlAttribute.Href, string.Concat("#", tabPage.ClientId));
                    writer.AddAttribute("ea-tabpage-index", tabPageIndex);
                    writer.AddAttribute("data-bs-toggle", "tab");
                }

                writer.RenderBeginTag(HtmlTag.A);
                tabPage.RenderHead(writer);
                // </a>
                writer.RenderEndTag();
                // </li>
                writer.RenderEndTag();
            }
            // </ul>
            writer.RenderEndTag();

            writer.AddAttribute(HtmlAttribute.Class, "tab-content");
            writer.RenderBeginTag(HtmlTag.Div);
            for (int i = 0; i < pageCount; i++)
            {
                TabPage tabPage = (TabPage)Controls[i];
                string tabPageIndex = tabPage.PageIndex;
                bool isActive = IsActivePage(CurrentActivePageName, tabPageIndex, i);
                writer.AddAttribute(HtmlAttribute.Class, isActive ? "tab-pane active" : "tab-pane");
                writer.AddAttribute(HtmlAttribute.Id, tabPage.ClientId);
                writer.RenderBeginTag(HtmlTag.Div);
                if (isActive || !IsDesigningControl)
                {
                    // 设计时不呈现隐藏标签（隐藏控件无法计算大小位置，会干扰正常设计）
                    tabPage.RenderContent(writer);
                }
                // </div>
                writer.RenderEndTag();
            }
            // </div>
            writer.RenderEndTag();

            // 记录当前页
            writer.RenderInputHidden(CurrentActivePageNameUniqueId, CurrentActivePageName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="headControl"></param>
        /// <param name="contentControl"></param>
        /// <returns></returns>
        public TabPage Create(Control headControl, Control contentControl)
        {
            TabPage tabPage = new TabPage();
            Controls.Add(tabPage);
            tabPage.Head.Add(headControl);
            tabPage.Content.Add(contentControl);
            return tabPage;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="headText"></param>
        /// <param name="contentControl"></param>
        /// <returns></returns>
        public TabPage Create(string headText, Control contentControl)
        {
            TabPage tabPage = new TabPage();
            Controls.Add(tabPage);
            tabPage.Head.Add(new HtmlText(headText));
            tabPage.Content.Add(contentControl);
            return tabPage;
        }
    }
}
