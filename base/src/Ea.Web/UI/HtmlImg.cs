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
using Ea.Globalization;
using Ea.Json;
using Ea.Net;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Img)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("b0d77403-c5c8-461c-8cf2-6575a1fe5c1b")] //0374d7b0c8c51c468cf26575a1fe5c1b
    public class HtmlImg: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlImg()
            : base(HtmlTag.Img)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(HtmlImg))]
        public virtual string Src
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(HtmlImg))]
        public virtual string SrcOriginal
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(NullImageType.EmptyText)]
        public virtual NullImageType NullImageType
        {
            get;
            set;
        } = NullImageType.EmptyText;

        /// <summary>
        /// 
        /// </summary>
        public virtual AbstractText NullText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Width
        {
            get;
            set;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlImg SetWidth(int value)
        {
            Width = value;
            return this;
        }

        /// <summary>
        /// 实际宽度（内部处理，有值时优先处理）
        /// </summary>
        protected int ActualWidth
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Height
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlImg SetHeight(int value)
        {
            Height = value;
            return this;
        }

        /// <summary>
        /// 实际高度（内部处理，有值时优先处理）
        /// </summary>
        protected int ActualHeight
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractText Alt
        {
            get;
            set;
        }

        /// <summary>
        /// 启用Viewer.js来查看图片
        /// </summary>
        public bool EnableViewer
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (EnableViewer)
            {
                IsShowClientId = true;
                JavascriptBuilder js = new JavascriptBuilder("new Viewer(").JQuery(this).Append(".get(0)")
                    .Comma(new JsonObject().AddValue("url", "data-original")).Append(");");
                Script.RegisterAfterJs(js);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);

            if (String.IsNullOrEmpty(Src))
            {
                if (NullImageType != NullImageType.None)
                {
                    value.Add(HtmlAttribute.Src, CreateNullImageUrl());
                }
            }
            else
            {
                string src = Request.ResolveUrl(RunningContext, Src);
                value.Add(HtmlAttribute.Src, src);

                string srcOriginal = src;
                if (!string.IsNullOrEmpty(SrcOriginal))
                {
                    srcOriginal = Request.ResolveUrl(RunningContext, SrcOriginal);
                }
                if (!string.IsNullOrEmpty(srcOriginal))
                {
                    value.Add("data-original", srcOriginal);
                }
            }

            if (Alt != null && !IsDesigningControl)
            {
                string alt = Alt.Get(RunningContext);
                value.Add(HtmlAttribute.Alt, alt);
            }

            if (ActualWidth > 0 || ActualHeight > 0)
            {
                // 优先采用实际宽度和高度
                if (ActualWidth > 0)
                {
                    value.Add(HtmlAttribute.Width, ActualWidth.ToString());
                }
                if (ActualHeight > 0)
                {
                    value.Add(HtmlAttribute.Height, ActualHeight.ToString());
                }
            }
            else
            {
                if (Width > 0)
                {
                    value.Add(HtmlAttribute.Width, Width.ToString());
                }
                if (Height > 0)
                {
                    value.Add(HtmlAttribute.Height, Height.ToString());
                }
            }
        }

        #region 空图-可以为文字或头像

        /// <summary>
        /// 生成空图片的地址（内联 SVG，可用于图片地址或背景地址）
        /// </summary>
        /// <returns></returns>
        protected internal string CreateNullImageUrl()
        {
            return WebUtil.BuildSvgInline(CreateNullImageSvg());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected string CreateNullImageSvg()
        {
            switch (NullImageType)
            {
                case NullImageType.EmptyText:
                    return CreateNullTextImageSvg();

                case NullImageType.Nobody:
                    return CreateNobodyImageSvg();

                default:
                    throw new NotSupportedException(NullImageType.ToString());
            }
        }

        /// <summary>
        /// 空白文字图
        /// </summary>
        /// <returns></returns>
        private string CreateNullTextImageSvg()
        {
            EncodingStringWriter stringWriter;
            HtmlWriter writer = new HtmlWriter(stringWriter = new EncodingStringWriter());
            writer.AddAttribute("xmlns", "http://www.w3.org/2000/svg");
            writer.AddStyleAttribute("text-anchor", "middle");
            writer.AddStyleAttribute("user-select", "none");
            if (Width > 0)
            {
                writer.AddAttribute(HtmlAttribute.Width, Width.ToString());
            }
            else
            {
                writer.AddAttribute(HtmlAttribute.Width, "100%");
            }
            if (Height > 0)
            {
                writer.AddAttribute(HtmlAttribute.Height, Height.ToString());
            }
            writer.RenderBeginTag("svg");

            // 标题
            writer.RenderBeginTag(HtmlTag.Title);
            writer.RenderEndTag();

            // 矩形
            writer.AddAttribute(HtmlAttribute.Width, "100%");
            writer.AddAttribute(HtmlAttribute.Height, "100%");
            writer.AddAttribute("fill", "#e9ecef");
            writer.RenderBeginTag("rect");
            writer.RenderEndTag();

            // 文字
            writer.AddAttribute("x", "50%");
            writer.AddAttribute("y", "50%");
            writer.AddAttribute("fill", "#999");
            writer.AddAttribute("dy", "0.3em");
            writer.RenderBeginTag("text");
            //
            HttpUtil.HtmlEncode(GetNullText(), writer);
            writer.RenderEndTag();

            // <svg>
            writer.RenderEndTag();

            writer.Flush();
            return stringWriter.ToString();
        }

        /// <summary>
        /// 空白头像图
        /// </summary>
        /// <returns></returns>
        private string CreateNobodyImageSvg()
        {
            EncodingStringWriter stringWriter;
            HtmlWriter writer = new HtmlWriter(stringWriter = new EncodingStringWriter());
            writer.AddStyleAttribute(HtmlStyle.BackgroundColor, "#bbb");
            writer.AddAttribute("fill", "#888");
            writer.AddAttribute("viewBox", "0 0 16 16");
            if (Width > 0)
            {
                writer.AddAttribute(HtmlAttribute.Width, Width.ToString());
            }
            else
            {
                writer.AddAttribute(HtmlAttribute.Width, "64");
            }
            if (Height > 0)
            {
                writer.AddAttribute(HtmlAttribute.Height, Height.ToString());
            }
            else
            {
                writer.AddAttribute(HtmlAttribute.Height, "64");
            }
            writer.AddAttribute("xmlns", "http://www.w3.org/2000/svg");
            writer.RenderBeginTag("svg");

            writer.AddAttribute("d", "M3 14s-1 0-1-1 1-4 6-4 6 3 6 4-1 1-1 1H3zm5-6a3 3 0 100-6 3 3 0 000 6z");
            writer.RenderBeginTag("path");
            writer.RenderEndTag();

            // <svg>
            writer.RenderEndTag();

            writer.Flush();
            return stringWriter.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetNullText()
        {
            if (NullText == null)
            {
                return GetDefaultNullText();
            }

            string value = NullText.Get(RunningContext);
            return String.IsNullOrEmpty(value) ? GetDefaultNullText() : value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetDefaultNullText()
        {
            return Resource.GetString(UsualText.Empty) ?? UsualText.Empty.ToString();
        }

        #endregion
    }
}
