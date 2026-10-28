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
using Ea.Net;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页签面板(请求式)
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [Children(typeof(TabPage), true)]
    [GuidAttribute("bfd77403-5402-4c76-bd62-3a9e78fab8e0")] //0374d7bf0254764cbd623a9e78fab8e0
    public class RequestedTabControl : AbstractHtmlContainerElementControl
    {
        private string activePageIndex;
        private string actualRequestName;
        private DesigningTabPageIndividuality designingIndividuality;
        private bool designingIndividualityInitialized;

        /// <summary>
        /// 请求式标签面板
        /// </summary>
        public RequestedTabControl()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string RequestName
        {
            get;
            set;
        }

        /// <summary>
        /// 初始激活标签
        /// </summary>
        [XmlIgnoreValue("")]
        [PropertyDesigner(DataType2 = typeof(TabPage))]
        public string InitialActiveIndex
        {
            get;
            set;
        }

        /// <summary>
        /// 采用回发方式（这样可以保持页面其它参数不变）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool EnablePostBack
        {
            get;
            set;
        }

        /// <summary>
        /// 设计时高亮标签
        /// <para>仅作为个人设计信息：值来自个人习惯，且不写入元数据，切换标签不会导致元数据发生变化</para>
        /// </summary>
        [IndividualityProperty]
        [XmlIgnoreDynamic(typeof(IndividualityPropertyIgnorePredict))]
        [PropertyDesigner(DataType2 = typeof(TabPage))]
        public string DesigningActiveIndex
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

        #region 获取当前活动标签页索引（根据回发值或设计时指定）

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string ActualRequestName
        {
            get { return actualRequestName ??= string.IsNullOrEmpty(RequestName) ? UniqueId : RequestName; }
        }

        /// <summary>
        /// 获取当前活动标签页索引
        /// </summary>
        protected string ActivePageIndex
        {
            get
            {
                // 本方法有可能在无HttpContext时被触发（比如在CreateHandler时被触发）
                if (!IsProcessingRequest)
                {
                    return "0";
                }
                return activePageIndex ??= GetActivePageIndex();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetActivePageIndex()
        {
            if (IsDesigningControl)
            {
                return string.IsNullOrEmpty(DesigningActiveIndex) ? "0" : DesigningActiveIndex;
            }

            string pageIndex;
            if (!(EnablePostBack ? Form : QueryString).TryGet(ActualRequestName, out pageIndex))
            {
                pageIndex = InitialActiveIndex;
            }

            if (pageIndex == null)
            {
                pageIndex = String.Empty;
            }
            return pageIndex;
        }

        #endregion

        /// <summary>
        /// 处理标签内容可见性（多次调用，尽早处理可见性，减少不必要的控件生命期）
        /// </summary>
        private void ProcessTabPageContentVisible()
        {
            int pageCount = Controls.Count;
            if (pageCount == 0)
            {
                return;
            }

            // 找到匹配标签
            TabPage activePage = null;
            if (IsDesigningControl)
            {
                // 设计时，增加索引判断当前标签
                foreach (TabPage tabPage in Controls)
                {
                    string designingPageIndex = tabPage.PageIndex;
                    if (designingPageIndex == ActivePageIndex)
                    {
                        activePage = tabPage;
                        break;
                    }
                }
            }
            else
            {
                // 运行时
                foreach (TabPage tabPage in Controls)
                {
                    if (!tabPage.Visible)
                    {
                        continue;
                    }
                    if (tabPage.PageIndex == ActivePageIndex)
                    {
                        activePage = tabPage;
                        break;
                    }
                }
            }

            // 找不到时取第一个可见标签
            if (activePage == null)
            {
                foreach (TabPage tabPage in Controls)
                {
                    if (IsDesigningControl || tabPage.Visible)
                    {
                        activePage = tabPage;
                        break;
                    }
                }
            }

            foreach (TabPage tabPage in Controls)
            {
                // 当前标签内容的可见，非当前标签不可见，提高效率
                tabPage.Content.Owner.Visible = tabPage == activePage;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void Ready()
        {
            base.Ready();
            ProcessTabPageContentVisible();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();
            ProcessTabPageContentVisible();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string ExecuteCssName()
        {
            return CssUtil.JoinName(TabControl.BASE_CSS_NAME, base.ExecuteCssName());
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

            ProcessTabPageContentVisible();

            writer.AddAttribute(HtmlAttribute.Class, "nav nav-tabs");
            writer.RenderBeginTag(HtmlTag.Ul);
            SimpleUrlBuilder urlBuilderTemplate = null;
            if (!IsDesigningControl)
            {
                urlBuilderTemplate = new SimpleUrlBuilder(Request.UnrewritedUrl);
                urlBuilderTemplate = UrlBuilder.ClearHistories(urlBuilderTemplate);
            }
            foreach (TabPage tabPage in Controls)
            {
                if (!IsDesigningControl && !tabPage.Visible)
                {
                    continue;
                }

                writer.AddAttribute(HtmlAttribute.Class, "nav-item");
                writer.RenderBeginTag(HtmlTag.Li);

                if (tabPage.Content.Owner.Visible)
                {
                    writer.AddAttribute(HtmlAttribute.Class, "nav-link active");
                }
                else
                {
                    writer.AddAttribute(HtmlAttribute.Class, "nav-link");
                }
                if (EnablePostBack)
                {
                    // 回发方式
                    writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                    if (!IsDesigningControl)
                    {
                        JavascriptBuilder jsBuilder = new JavascriptBuilder()
                            .JQuery(this).Append(".val(").String(tabPage.PageIndex).RightBracketSemicolon()
                            .Append(Script.GetConfirmPostBackJs(null, null));
                        writer.AddAttribute(HtmlAttribute.Onclick, jsBuilder.ToString());
                    }
                }
                else
                {
                    // 链接方式
                    if (IsDesigningControl || urlBuilderTemplate == null)
                    {
                        writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                    }
                    else
                    {
                        SimpleUrlBuilder urlBuilder = urlBuilderTemplate.Clone();
                        urlBuilder.Add(ActualRequestName, tabPage.PageIndex, true);
                        writer.AddAttribute(HtmlAttribute.Href, urlBuilder.ToUrl(RunningContext));
                    }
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
            foreach (TabPage tabPage in Controls)
            {
                // 标签页隐藏
                if (!IsDesigningControl && !tabPage.Visible)
                {
                    continue;
                }

                writer.AddAttribute(HtmlAttribute.Class, tabPage.Content.Owner.Visible ? "tab-pane active" : "tab-pane");
                writer.RenderBeginTag(HtmlTag.Div);
                tabPage.RenderContent(writer);
                // 记录当前激活标签
                if (EnablePostBack && tabPage.Content.Owner.Visible)
                {
                    writer.RenderInputHidden(ClientId, ActualRequestName, tabPage.PageIndex);
                }
                // </div>
                writer.RenderEndTag();
            }

            // </div>
            writer.RenderEndTag();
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            ProcessTabPageContentVisible();
            base.CollectControl(prodromal);
            //foreach(TabPage tabPage in Controls)
            //{
            //    if (tabPage.Visible)
            //    {
            //        tabPage.Head.Owner.CollectControl(prodromal);
            //        if (tabPage.Content.Owner.Visible)
            //        {
            //            tabPage.Content.Owner.CollectControl(prodromal);
            //        }
            //    }
            //}
        }
    }
}
