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
using Ea.Json;
using Ea.Web.Css;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [SpecialParent(typeof(DynamicTable), true)]
    public abstract class DynamicTableColumn : Control, IMultipartsControl
    {
        private HtmlInlineCssStyle style;
        private CssName cssName;
        private HtmlInlineCssStyle headStyle;
        private CssName headCssName;
        private HtmlInlineCssStyle bodyStyle;
        private CssName bodyCssName;
        private HtmlInlineCssStyle footStyle;
        private CssName footCssName;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Width
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlInlineCssStyle Style
        {
            get { return style ??= new HtmlInlineCssStyle(); }
            set { style = value; }
        }

        /// <summary>
        /// Css样式名（支持多样式名称）
        /// </summary>
        public CssName CssName
        {
            get
            {
                if (cssName == null)
                {
                    cssName = new CssName();
                }
                return cssName;
            }
            set { cssName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        public HtmlInlineCssStyle HeadStyle
        {
            get { return headStyle ??= new HtmlInlineCssStyle(); }
            set { headStyle = value; }
        }

        /// <summary>
        /// Css样式名（支持多样式名称）
        /// </summary>
        [AdvancedProperty]
        public CssName HeadCssName
        {
            get
            {
                if (headCssName == null)
                {
                    headCssName = new CssName();
                }
                return headCssName;
            }
            set { headCssName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        public HtmlInlineCssStyle BodyStyle
        {
            get { return bodyStyle ??= new HtmlInlineCssStyle(); }
            set { bodyStyle = value; }
        }

        /// <summary>
        /// Css样式名（支持多样式名称）
        /// </summary>
        [AdvancedProperty]
        public CssName BodyCssName
        {
            get
            {
                if (bodyCssName == null)
                {
                    bodyCssName = new CssName();
                }
                return bodyCssName;
            }
            set { bodyCssName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        public HtmlInlineCssStyle FootStyle
        {
            get { return footStyle ??= new HtmlInlineCssStyle(); }
            set { footStyle = value; }
        }

        /// <summary>
        /// Css样式名（支持多样式名称）
        /// </summary>
        [AdvancedProperty]
        public CssName FootCssName
        {
            get
            {
                if (footCssName == null)
                {
                    footCssName = new CssName();
                }
                return footCssName;
            }
            set { footCssName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityRuntimeAccess"></param>
        /// <returns></returns>
        internal string BuildColumnJavascript(BentityRuntimeAccess bentityRuntimeAccess)
        {
            JsonDictionary columnOptions = new JsonDictionary();
            BuildColumnOptions(columnOptions, bentityRuntimeAccess);

            string style = CssUtil.JoinStyle(Style.Properties.GetStyle(RunningContext, Request), BodyStyle.Properties.GetStyle(RunningContext, Request));
            if (!string.IsNullOrEmpty(style))
            {
                columnOptions.Add("style", style);
            }

            string css = CssUtil.JoinName(CssName.Execute(RunningContext, this), BodyCssName.Execute(RunningContext, this));
            if (!string.IsNullOrEmpty(css))
            {
                columnOptions.Add("css", css);
            }

            return new JavascriptBuilder()
                .Append("new ").Append(GetColumnClientTypeName()).Append("(")
                .Append(columnOptions)
                .Append(")")
                .ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnOptions"></param>
        /// <param name="bentityRuntimeAccess"></param>
        protected virtual void BuildColumnOptions(JsonDictionary columnOptions, BentityRuntimeAccess bentityRuntimeAccess)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual string GetColumnClientTypeName()
        {
            return "Ea.Data.DynamicTableColumn";
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            SetWidth();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();
            SetWidth();
        }

        /// <summary>
        /// 
        /// </summary>
        private void SetWidth()
        {
            if (Width > 0)
            {
                Style.Add(HtmlStyle.Width, Width);
            }
        }

        #region 呈现

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void BeforeRenderHead(HtmlWriter writer)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderHead(HtmlWriter writer)
        {
            BeforeRenderHead(writer);

            Style.InternalAddAttribute(RunningContext, Request, writer);
            HeadStyle.InternalAddAttribute(RunningContext, Request, writer);

            string css = CssUtil.JoinName(CssName.Execute(RunningContext, this), HeadCssName.Execute(RunningContext, this));
            if (!string.IsNullOrEmpty(css))
            {
                writer.AddAttribute(HtmlAttribute.Class, css);
            }

            writer.RenderBeginTag(HtmlTag.Td);
            RenderHeadContent(writer);
            // </td>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderHeadContent(HtmlWriter writer)
        {
            writer.Write("&nbsp;");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderBody(HtmlWriter writer)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderFoot(HtmlWriter writer)
        {
            Style.InternalAddAttribute(RunningContext, Request, writer);
            FootStyle.InternalAddAttribute(RunningContext, Request, writer);

            string css = CssUtil.JoinName(CssName.Execute(RunningContext, this), FootCssName.Execute(RunningContext, this));
            if (!string.IsNullOrEmpty(css))
            {
                writer.AddAttribute(HtmlAttribute.Class, css);
            }

            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("&nbsp;");
            // </td>
            writer.RenderEndTag();
        }

        #endregion

        #region 设计时呈现

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderHeadOnDesigning(HtmlWriter writer)
        {
            if(IsDesignable)
            {
                writer.AddAttribute(HtmlAttribute.Id, JoinClientId(ClientId, "0"));
            }

            BeforeRenderHead(writer);

            Style.InternalAddAttribute(RunningContext, Request, writer);
            HeadStyle.InternalAddAttribute(RunningContext, Request, writer);

            string css = CssUtil.JoinName(CssName.Execute(RunningContext, this), HeadCssName.Execute(RunningContext, this));
            if (!string.IsNullOrEmpty(css))
            {
                writer.AddAttribute(HtmlAttribute.Class, css);
            }

            writer.RenderBeginTag(HtmlTag.Td);
            RenderHeadContentOnDesigning(writer);
            // </td>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderHeadContentOnDesigning(HtmlWriter writer)
        {
            RenderHeadContent(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderBodyOnDesigning(HtmlWriter writer)
        {
            if (IsDesignable)
            {
                writer.AddAttribute(HtmlAttribute.Id, JoinClientId(ClientId, "1"));
            }
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("&nbsp;");
            // </td>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void RenderFootOnDesigning(HtmlWriter writer)
        {
            if (IsDesignable)
            {
                writer.AddAttribute(HtmlAttribute.Id, JoinClientId(ClientId, "2"));
            }
            Style.InternalAddAttribute(RunningContext, Request, writer);
            FootStyle.InternalAddAttribute(RunningContext, Request, writer);

            string css = CssUtil.JoinName(CssName.Execute(RunningContext, this), FootCssName.Execute(RunningContext, this));
            if (!string.IsNullOrEmpty(css))
            {
                writer.AddAttribute(HtmlAttribute.Class, css);
            }

            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("&nbsp;");
            // </td>
            writer.RenderEndTag();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        string[] IMultipartsControl.GetPartClientIds()
        {
            return new string[]
                         {
                             JoinClientId(ClientId, "0"),
                             JoinClientId(ClientId, "1"),
                             JoinClientId(ClientId, "2")
                         };
        }
    }
}
