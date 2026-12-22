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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Globalization;
using Ea.Json;
using Ea.Net;
using Ea.Web.Responsive;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 超链接控件
    /// </summary>
    [HtmlTag(HtmlTag.A)]
    public abstract class AbstractHtmlA : AbstractHtmlContainerElementControl, IResponderKeyControl
    {
        private ResponderKey responderKey;
        private NameObjectCollection parameters;
        private QueryStringFilling queryStringFilling;

        private Type unevaluatedResponderType;
        string _href;

        /// <summary>
        /// 
        /// </summary>
        public AbstractHtmlA()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractHtmlA(DataResourceCreatingType dataResourceCreatingType) : base(HtmlTag.A, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 响应者标识（优先采用）
        /// </summary>
        public virtual ResponderKey ResponderKey
        {
            get { return responderKey; }
            set { SetResponderKeyInternal(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetResponderKey(ResponderKey value)
        {
            return SetResponderKeyInternal(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public AbstractHtmlA SetResponder<T>()
        {
            if (HasRunningContext())
            {
                return SetResponderKeyInternal(Responder.Get<T>(RunningContext).Key);
            }
            unevaluatedResponderType = typeof(T);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderType"></param>
        /// <returns></returns>
        public AbstractHtmlA SetResponder(Type responderType)
        {
            ArgumentValidation.CheckNull(nameof(responderType), responderType);
            if (HasRunningContext())
            {
                return SetResponderKeyInternal(Responder.Get(RunningContext, responderType).Key);
            }
            unevaluatedResponderType = responderType;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected AbstractHtmlA SetResponderKeyInternal(ResponderKey value)
        {
            if (LifePeriod >= ControlLifePeriod.PreRender)
            {
                throw new CodeException(String.Format("Set {0} responder too late, Please invoke SetResponderKey before PreRender.", GetType()));
            }
            if (queryStringFilling != null)
            {
                queryStringFilling.ResponderKey = value;
            }
            responderKey = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual QueryStringFilling QueryStringFilling
        {
            get => queryStringFilling ?? SetQueryStringFilling(new QueryStringFilling());
            set => SetQueryStringFilling(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filling"></param>
        /// <returns></returns>
        private QueryStringFilling SetQueryStringFilling(QueryStringFilling filling)
        {
            if (filling != null)
            {
                filling.SetParentMetaModel(this);
                filling.PropertyName = nameof(QueryStringFilling);
                filling.ResponderKey = responderKey;
            }
            return queryStringFilling = filling;
        }

        /// <summary>
        /// 直接地址，仅当响应者标识为空时生效
        /// </summary>
        [XmlIgnore]
        public virtual string Href
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetHref(string value)
        {
            Href = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public AbstractHtmlA SetHrefVoid0()
        {
            Href = JsUtil.HREF_JS_VOID0;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetHref(IRunningContext runningContext)
        {
            return Href;
        }

        /// <summary>
        /// 链接参数集合
        /// </summary>
        public NameObjectCollection Parameters
        {
            get { return parameters ??= new NameObjectCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA AddParameter(string name, object value)
        {
            Parameters.Add(name, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetTarget(AnchorTarget value)
        {
            UsualTarget = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Download
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetDownload(bool value)
        {
            Download = value;
            return this;
        }

        /// <summary>
        /// 启用历史路径栈功能
        /// </summary>
        [XmlIgnoreValue(true)]
        public virtual bool EnableHistory
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetEnableHistory(bool value)
        {
            EnableHistory = value;
            return this;
        }

        /// <summary>
        /// 链接预设目标（默认值None）
        /// </summary>
        [PropertyDesigner(InstantSaving = true)]
        [XmlIgnoreValue(AnchorTarget.None)]
        public AnchorTarget UsualTarget
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetUsualTarget(AnchorTarget value)
        {
            UsualTarget = value;
            return this;
        }

        /// <summary>
        /// 启用预设目标样式（比如新窗口的链接显示不同的样式）
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnableUsualTargetCss
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 模态窗口预设大小
        /// </summary>
        [XmlIgnoreValue(ModalSize.ExtraLarge)]
        public ModalSize UsualModalSize
        {
            get;
            set;
        } = ModalSize.ExtraLarge;

        /// <summary>
        /// 模态窗口自定义大小
        /// </summary>
        public Int32Dimension CustomizedModalSize
        {
            get;
            set;
        }

        /// <summary>
        /// 侧滑区域大小，支持长度单位，如：百分比、px、rem等
        /// </summary>
        [XmlIgnoreValue("")]
        public string OffcanvasSize
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetModalSize(ModalSize value)
        {
            UsualModalSize = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public AbstractHtmlA SetModalSize(int width, int height)
        {
            CustomizedModalSize = new Int32Dimension(width, height);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="returnAction"></param>
        /// <returns></returns>
        public AbstractHtmlA SetModal(ModalSize value, ModalReturnAction returnAction)
        {
            UsualTarget = AnchorTarget.Modal;
            UsualModalSize = value;
            ModalReturnAction = returnAction;
            return this;
        }

        /// <summary>
        /// 模态窗口返回动作
        /// </summary>
        [XmlIgnoreValue(ModalReturnAction.None)]
        public ModalReturnAction ModalReturnAction
        {
            get;
            set;
        } = ModalReturnAction.None;

        /// <summary>
        /// 设置模态窗口返回动作
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetModalReturnAction(ModalReturnAction value)
        {
            ModalReturnAction = value;
            return this;
        }

        /// <summary>
        /// 外局部刷新控件
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(IDesignIdControl), IgnoreDynamicPredict = typeof(IgnoreDynamicPredictExternalPartial))]
        public Comb ExternalPartialId
        {
            get;
            set;
        }

        /// <summary>
        /// 目标为页面级（刷新后更新浏览器地址和标题），仅在外局部刷新控件不为空时有效
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool PartialPageLevel
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 设置目标是否为页面级
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlA SetPartialPageLevel(bool value)
        {
            PartialPageLevel = value;
            return this;
        }

        /// <summary>
        /// 启用预获取
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool PrefetchEnable { get; set; } = false;

        /// <summary>
        /// 双击时触发（如：表格行双击）
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool DblclickInvoke
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 呈现前方法，在此设置链接控件的属性，之后进行统一处理
        /// </summary>
        protected virtual void PreRendering()
        {
            if (unevaluatedResponderType != null && ResponderKey.IsEmpty)
            {
                ResponderKey = Responder.Get(RunningContext, unevaluatedResponderType).Key;
            }

            if (!ResponderKey.IsEmpty)
            {
                Responder responder = Responder.Get(RunningContext, ResponderKey);
                if (!responder.Check(RunningContext, true))
                {
                    Visible = false;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override sealed void PreRender()
        {
            base.PreRender();

            PreRendering();
            if (!Visible)
            {
                return;
            }

            UrlBuilder urlBuilder = null;
            if (!ResponderKey.IsEmpty)
            {
                // 区分单模版和多模版，尽量减少涉及的元模型，确保在系统异常时，链接也能正常执行。
                if (ResponderKey.IsSingle)
                {
                    ResponderMold mold = ResponderMold.GetManager(Kernel).Get(ResponderKey.MoldId);
                    if (mold.Check(RunningContext, true))
                    {
                        urlBuilder = new UrlBuilder(mold);
                        urlBuilder.BatchAdd(Parameters);
                    }
                }
                else
                {
                    Responder responder = Responder.Get(RunningContext, ResponderKey);
                    if (responder.Check(RunningContext, true))
                    {
                        urlBuilder = new UrlBuilder(responder);
                        urlBuilder.BatchAdd(Parameters);
                    }
                }

                if (urlBuilder != null && QueryStringFilling != null && !QueryStringFilling.IsEmpty)
                {
                    QueryStringFilling.Execute(RunningContext, CreateExpressionContext(), urlBuilder.Parameters);
                }
            }

            // 处理模态窗口参数
            if (UsualTarget == AnchorTarget.Modal && urlBuilder != null)
            {
                IsShowClientId = true;
                urlBuilder.Add(SYS_PARAM_MODAL_FLAG, true);
            }

            _href = null;
            if(urlBuilder != null)
            {
                _href = urlBuilder.ToAbsoluteUrl(RunningContext, Request);
            }
            else
            {
                string evaluedHref = GetHref(RunningContext);
                if(!string.IsNullOrEmpty(evaluedHref))
                {
                    _href = new SimpleUrlBuilder(Request.ResolveUrl(evaluedHref)).BatchAdd(Parameters).ToUrl(RunningContext);
                }
            }

            JavascriptBuilder onclickJsBuilder = new JavascriptBuilder();

            if(_href != null)
            {
                if (UsualTarget == AnchorTarget.Mdi)
                {
                    // 打开到（多文档窗口的）新标签
                    onclickJsBuilder.Append("Ea.Pages.openMdi('").Append(JsUtil.Escape(_href)).Append("');");
                    Attributes.Add(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                }
                else if (UsualTarget == AnchorTarget.Modal)
                {
                    // 弹出模式对话窗口
                    onclickJsBuilder.Append("Ea.modal(")
                        .String(_href);
                    // 窗口大小
                    AppendModalSize(onclickJsBuilder);
                    // 选项
                    onclickJsBuilder.Comma(BuildModalOptions())
                        .Append(");");
                    Attributes.Add(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
                }
                else
                {
                    Attributes.Add(HtmlAttribute.Href, _href);
                }

                if (EnableUsualTargetCss)
                {
                    switch (UsualTarget)
                    {
                        case AnchorTarget.None:
                        case AnchorTarget.Self:
                            break;

                        default:
                            CssName.Add($"a-{UsualTarget.ToString().ToLower()}");
                            break;
                    }
                }
            }
            else
            {
                CssName.Add("disabled");
            }

            if (UsualTarget == AnchorTarget.MasterPagePlaceHolder)
            {
                // 母板占位区
                if (Page.MasterPagePlaceHolder != null)
                {
                    Attributes.Add("ea-external-ppci", Page.MasterPagePlaceHolder.ClientId);
                }
            }
            else if (UsualTarget == AnchorTarget.PartialBody)
            {
                // 文档根
                Attributes.Add("ea-external-ppci", CLIENT_ID_SPLITTER_STR);
            }
            else if (!ExternalPartialId.IsEmpty)
            {
                // 外局部刷新
                DesigningInformation designingInformation = GetDesigningInformation();
                if (designingInformation != null)
                {
                    DesigningControlInformation designingControlInformation = designingInformation.Get(ExternalPartialId);
                    if (designingControlInformation != null)
                    {
                        Attributes.Add("ea-external-ppci", designingControlInformation.Control.ClientId);

                        // 目标为页面级时，刷新后同步更新浏览器地址和标题
                        if (PartialPageLevel)
                        {
                            Attributes.Add(WebUtil.ATTRIBUTE_EA_PAGE_LEVEL, "1");
                        }
                    }
                }
            }
            else
            {
                // 历史压栈
                if (EnableHistory && (UsualTarget == AnchorTarget.None || UsualTarget == AnchorTarget.Self) && _href != null)
                {
                    Attributes.Add("ea-history", "1");
                }
            }
            string onclickJs = onclickJsBuilder.ToString();
            if (!string.IsNullOrEmpty(onclickJs))
            {
                Attributes.Add(HtmlAttribute.Onclick, onclickJs);
            }

            string target = GetTarget(UsualTarget);
            if(!string.IsNullOrEmpty(target))
            {
                Attributes.Add(HtmlAttribute.Target, target);
            }

            // 下载
            if (Download)
            {
                Attributes.Add("download", null);
            }

            if (DblclickInvoke)
            {
                Attributes.Add("ea-dblclick-invoke", null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();
            Attributes.Add(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
            if (EnableUsualTargetCss)
            {
                switch (UsualTarget)
                {
                    case AnchorTarget.None:
                    case AnchorTarget.Self:
                        break;

                    default:
                        CssName.Add($"a-{UsualTarget.ToString().ToLower()}");
                        break;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsBuilder"></param>
        private void AppendModalSize(JavascriptBuilder jsBuilder)
        {
            switch(UsualModalSize)
            {
                case ModalSize.Customized:
                    jsBuilder.Comma(new JsonObject().AddValue("width", CustomizedModalSize.Width).AddValue("height", CustomizedModalSize.Height));
                    break;

                default:
                    jsBuilder.CommaString(UsualModalSize.ToString());
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private JsonObject BuildModalOptions()
        {
            return new JsonObject()
                .AddValue("invoker", ClientId)
                .AddValue("onReturn", ModalReturnAction.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);

            if (PrefetchEnable && !string.IsNullOrEmpty(_href))
            {
                SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder(_href);
                if (UsualTarget == AnchorTarget.PartialPanel && !ExternalPartialId.IsEmpty)
                {
                    DesigningInformation designingInformation = GetDesigningInformation();
                    if (designingInformation != null)
                    {
                        DesigningControlInformation designingControlInformation = designingInformation.Get(ExternalPartialId);
                        if (designingControlInformation != null)
                        {
                            urlBuilder.Add(WebUtil.QUERY_PARAM_PPCI, designingControlInformation.Control.ClientId);
                        }
                    }
                }
                else if (UsualTarget == AnchorTarget.MasterPagePlaceHolder)
                {
                    if (Page.MasterPagePlaceHolder != null)
                    {
                        urlBuilder.Add(WebUtil.QUERY_PARAM_PPCI, Page.MasterPagePlaceHolder.ClientId);
                    }
                }
                else if (UsualTarget == AnchorTarget.PartialBody)
                {
                    // 文档根
                    urlBuilder.Add(WebUtil.QUERY_PARAM_PPCI, CLIENT_ID_SPLITTER);
                }
                else
                {
                    PageMain pageMain = Page.FindControl<PageMain>();
                    if (pageMain != null)
                    {
                        urlBuilder.Add(WebUtil.QUERY_PARAM_PPCI, pageMain.ClientId);
                    }
                }

                // 页面级目标（主面板、文档根，或声明为页面级的外局部刷新）时，预取地址带上页面级标记，与实际请求保持一致
                bool pageLevel = UsualTarget != AnchorTarget.MasterPagePlaceHolder
                    && !(UsualTarget == AnchorTarget.PartialPanel && !ExternalPartialId.IsEmpty && !PartialPageLevel);
                if (pageLevel)
                {
                    urlBuilder.Add(WebUtil.QUERY_PARAM_PAGE_LEVEL, 1);
                }

                writer.AddAttribute(HtmlAttribute.Rel, "prefetch");
                writer.AddAttribute(HtmlAttribute.Href, urlBuilder.ToUrl(RunningContext));
                writer.RenderBeginTag(HtmlTag.Link);
                writer.RenderEndTag();
            }
        }

        #region 设计时加入新控件后初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            if (Parent != null && Parent.Parent is MdiHead)
            {
                CssName.Add(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
            }

            if (ResponderKey.IsEmpty)
            {
                SetContent(new TypeText(GetType()));
            }
            else
            {
                ResponderExtension responderExtension = Responder.Get(runningContext, ResponderKey).GetExtension(runningContext);
                SetContent(new MetaModelText() { Key = MetaUtil.BuildKey(responderExtension) });
            }
        }

        #endregion

        #region 数据上下文绑定事件

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="handler"></param>
        /// <returns></returns>
        public AbstractHtmlA AddDataBinding<T>(Action<AbstractHtmlA, T> handler)
        {
            AddDataBinding(delegate(DataContext dataContext, Control control)
                                    {
                                        AbstractHtmlA lnk = control.As<AbstractHtmlA>();
                                        if (handler != null)
                                        {
                                            handler(lnk, dataContext.Get<T>());
                                        }
                                    });
            return this;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        public AbstractHtmlA AddDataBinding(Action<DataContext, AbstractHtmlA> handler)
        {
            AddDataBinding(delegate(DataContext dataContext, Control control)
                                    {
                                        AbstractHtmlA lnk = control.As<AbstractHtmlA>();
                                        if (handler != null)
                                        {
                                            handler(dataContext, lnk);
                                        }
                                    });
            return this;
        }

        #endregion

        #region 静态帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public static string GetTarget(AnchorTarget target)
        {
            switch (target)
            {
                case AnchorTarget.None:
                    return null;

                case AnchorTarget.Blank:
                    return "_blank";

                case AnchorTarget.Self:
                    return "_self";

                case AnchorTarget.Parent:
                    return "_parent";

                case AnchorTarget.Top:
                    return "_top";
            }

            return null;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicPredictExternalPartial : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                AbstractHtmlA htmlA = (AbstractHtmlA)instance;
                return htmlA.UsualTarget != AnchorTarget.PartialPanel;
            }
        }
    }
}
