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

using Ea.Data;
using Ea.Globalization;
using Ea.Net;
using Ea.Text;
using Ea.Web.Iconic;
using Ea.Xml;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 容器型控件，允许有子控件
    /// </summary>
    [Children]
    public abstract class AbstractHtmlContainerElementControl : AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        protected AbstractHtmlContainerElementControl(HtmlTag tag) : base(tag)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractHtmlContainerElementControl(HtmlTag tag, DataResourceCreatingType dataResourceCreatingType): base(tag, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual AbstractText Content
        {
            get;
            set;
        }

        /// <summary>
        /// 内容（设计时）
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string DesigningContent
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetContent(AbstractText value)
        {
            Content = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetContent(AbstractText value, HtmlContentPosition position)
        {
            Content = value;
            ContentPosition = position;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetContent(string value)
        {
            Content = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetContent(string value, HtmlContentPosition position)
        {
            Content = value;
            ContentPosition = position;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetHtmlContent(string value)
        {
            Content = value;
            ContentAsHtml = true;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool ContentEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 内容作为HTML呈现
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool ContentAsHtml
        {
            get;
            set;
        }

        /// <summary>
        /// 内容呈现的位置
        /// </summary>
        [XmlIgnoreValue(HtmlContentPosition.Begin)]
        public virtual HtmlContentPosition ContentPosition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetContentPosition(HtmlContentPosition value)
        {
            ContentPosition = value;
            return this;
        }

        /// <summary>
        /// 控件为空时隐藏
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool IsHiddenIfEmpty
        {
            get;
            set;
        }

        /// <summary>
        /// 设置控件为空时隐藏
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetIsHiddenIfEmpty(bool value)
        {
            IsHiddenIfEmpty = value;
            return this;
        }

        /// <summary>
        /// 设计时显示
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool ShowOnDesigning
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        public virtual IconKey IconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetIcon(IconKey value)
        {
            IconKey = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetIcon(Icons value)
        {
            return SetIcon(new EnumIconKey(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetIcon(Bicons value)
        {
            return SetIcon(new EnumIconKey(value));
        }

        /// <summary>
        /// 设置随机图标（用于设计时生成布局）
        /// </summary>
        /// <returns></returns>
        public AbstractHtmlContainerElementControl SetIconRandom()
        {
            Bicons[] icons = Enum.GetValues<Bicons>();
            int index = new Random().Next(icons.Length);
            return SetIcon(icons[index]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);

            if (IsDesigningControl && ShowOnDesigning)
            {
                AddCss(CollapseCssName.Show);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (IsHiddenIfEmpty && IsEmptyContent() && (Controls.Count == 0 || !Controls.IsAnyVisible()))
            {
                Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (IsRunningControl)
            {
                if (IsHiddenIfEmpty && IsEmptyContent() && (Controls.Count == 0 || !Controls.IsAnyVisible()))
                {
                    return;
                }
            }
            base.Render(writer);
        }

        /// <summary>
        /// 呈现图标
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderIcon(HtmlWriter writer)
        {
            Icon icon;
            if (IconKey != null && Service<IIconService>().TryGet(IconKey, out icon))
            {
                if (Tag == HtmlTag.I)
                {
                    // 避免重复呈现I标签
                    writer.Write(icon.GetHtml());
                }
                else
                {
                    writer.AddAttribute(HtmlAttribute.Class, "icon");
                    writer.RenderBeginTag(HtmlTag.I);
                    writer.Write(icon.GetHtml());
                    writer.RenderEndTag();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderBeginContent(HtmlWriter writer)
        {
            switch (ContentPosition)
            {
                case HtmlContentPosition.Begin:
                    RenderContent(writer, false, false);
                    break;

                case HtmlContentPosition.BeginSpace:
                    RenderContent(writer, false, true);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderEndContent(HtmlWriter writer)
        {
            switch (ContentPosition)
            {
                case HtmlContentPosition.End:
                    RenderContent(writer, false, false);
                    break;

                case HtmlContentPosition.SpaceEnd:
                    RenderContent(writer, true, false);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            RenderIcon(writer);
            RenderBeginContent(writer);
            base.RenderChildren(writer);
            RenderEndContent(writer);

            if (IsDesigningControl)
            {
                if (IsEmptyContent() && Controls.Count == 0)
                {
                    RenderOnDesigningIfEmpty(writer);
                }
            }
        }

        /// <summary>
        /// 直接内容是否为空
        /// </summary>
        /// <returns></returns>
        public virtual bool IsEmptyContent()
        {
            return Content == null || string.IsNullOrEmpty(Content.Get(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderOnDesigningIfEmpty(HtmlWriter writer)
        {
        }

        /// <summary>
        /// 呈现文本内容
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="beforeSpace"></param>
        /// <param name="afterSpace"></param>
        private void RenderContent(HtmlWriter writer, bool beforeSpace, bool afterSpace)
        {
            if (beforeSpace)
            {
                writer.Write(Formatter.SPACE_CHAR);
            }

            string content = null;
            if (IsDesigningControl && !string.IsNullOrEmpty(DesigningContent))
            {
                // 友好的设计时内容
                content = DesigningContent;
            }
            else
            {
                if (Content != null)
                {
                    content = Content.Get(RunningContext);
                }
            }

            if (!string.IsNullOrEmpty(content))
            {
                if (ContentEvaluable && !IsDesigningControl)
                {
                    content = new DynamicText(content).Evaluate(RunningContext, CreateExpressionContext());
                }

                if (ContentAsHtml)
                {
                    writer.Write(content);
                }
                else
                {
                    HttpUtil.HtmlEncode(content, writer);
                }
            }

            if (afterSpace)
            {
                writer.Write(Formatter.SPACE_CHAR);
            }
        }
    }
}