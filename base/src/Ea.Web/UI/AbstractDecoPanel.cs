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

using Ea.Xml;
using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Ea.Web.UI
{
    /// <summary>
    /// 装饰边框面板基类（整宽整高填满上级容器）
    /// </summary>
    /// <remarks>
    /// 分三层：根控件（整宽整高、定位上下文）、SVG 装饰层（绝对定位铺满、不拦截鼠标）、内容槽（承载子控件）。
    /// SVG 统一使用 viewBox + preserveAspectRatio="none" 拉伸铺满，描边统一加 vector-effect="non-scaling-stroke"
    /// 以保证线宽不随各向异性缩放变形。
    /// </remarks>
    public abstract class AbstractDecoPanel : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 默认主色
        /// </summary>
        public const string DEFAULT_COLOR = "#5aa9ff";

        /// <summary>
        /// 默认底色
        /// </summary>
        public const string DEFAULT_BACKGROUND_COLOR = "#1c1f26";

        /// <summary>
        /// 设计基准宽度（SVG viewBox 宽度）
        /// </summary>
        public const int DESIGN_WIDTH = 300;

        /// <summary>
        /// 设计基准高度（SVG viewBox 高度）
        /// </summary>
        public const int DESIGN_HEIGHT = 200;

        private static readonly Regex COLOR_PATTERN = new Regex(
            @"^(#[0-9a-fA-F]{3,8}|rgba?\([0-9.,%\s]+\)|hsla?\([0-9.,%\s]+\)|[a-zA-Z]+)$",
            RegexOptions.Compiled);

        private static readonly Regex LENGTH_PATTERN = new Regex(
            @"^[0-9a-zA-Z%.,\s\-]+$",
            RegexOptions.Compiled);

        private string cachedToken;
        private bool layoutPrepared;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractDecoPanel() : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 主色（空值取默认 #5aa9ff）
        /// </summary>
        [XmlIgnoreValue("")]
        public string Color
        {
            get;
            set;
        }

        /// <summary>
        /// 底色（空值取默认 #1c1f26）
        /// </summary>
        [XmlIgnoreValue("")]
        public string BackgroundColor
        {
            get;
            set;
        }

        /// <summary>
        /// 底色不透明度（0~1，默认 0.3）
        /// </summary>
        public decimal BackgroundOpacity
        {
            get;
            set;
        } = 0.3m;

        /// <summary>
        /// 描边线宽（默认 1.5）
        /// </summary>
        public decimal LineWidth
        {
            get;
            set;
        } = 1.5m;

        /// <summary>
        /// 是否显示蓝色光晕
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Glow
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 内容区内边距（如 "8px"、"8px 12px"，留空表示不设置）
        /// </summary>
        [XmlIgnoreValue("")]
        public string ContentPadding
        {
            get;
            set;
        }

        /// <summary>
        /// SVG viewBox（设计基准坐标系）
        /// </summary>
        protected string ViewBox
        {
            get { return string.Concat("0 0 ", DESIGN_WIDTH.ToString(CultureInfo.InvariantCulture), " ", DESIGN_HEIGHT.ToString(CultureInfo.InvariantCulture)); }
        }

        /// <summary>
        /// SVG 内部标识后缀（同一页面内唯一，用于渐变等需要 id 引用之处）
        /// </summary>
        protected string UniqueToken
        {
            get
            {
                if (cachedToken != null)
                {
                    return cachedToken;
                }

                StringBuilder builder = new StringBuilder();
                foreach (char c in ClientId)
                {
                    if (char.IsLetterOrDigit(c))
                    {
                        builder.Append(c);
                    }
                }

                return cachedToken = builder.Length == 0 ? "ea" : builder.ToString();
            }
        }

        /// <summary>
        /// 装饰层内联样式（绝对定位铺满、不拦截鼠标）
        /// </summary>
        protected string DecorationStyle
        {
            get
            {
                StringBuilder builder = new StringBuilder()
                    .Append("position:absolute;left:0;top:0;width:100%;height:100%;")
                    .Append("pointer-events:none;z-index:0;overflow:visible;");
                if (Glow)
                {
                    builder.Append("filter:drop-shadow(").Append(GetColor()).Append(" 0 0 3px);");
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// 主色（带校验回退）
        /// </summary>
        /// <returns></returns>
        protected string GetColor()
        {
            return ValidateColor(Color, DEFAULT_COLOR);
        }

        /// <summary>
        /// 底色（带校验回退）
        /// </summary>
        /// <returns></returns>
        protected string GetBackgroundColor()
        {
            return ValidateColor(BackgroundColor, DEFAULT_BACKGROUND_COLOR);
        }

        /// <summary>
        /// 底色不透明度
        /// </summary>
        /// <returns></returns>
        protected decimal GetBackgroundOpacity()
        {
            return Clamp(BackgroundOpacity, 0m, 1m);
        }

        /// <summary>
        /// 描边线宽
        /// </summary>
        /// <returns></returns>
        protected decimal GetLineWidth()
        {
            return Clamp(LineWidth, 0.1m, 20m);
        }

        /// <summary>
        /// 数值格式化（不变文化、去除多余小数位）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected static string N(decimal value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 描边相关的 SVG 属性串
        /// </summary>
        /// <param name="opacity"></param>
        /// <param name="width"></param>
        /// <returns></returns>
        protected string StrokeAttributes(decimal opacity, decimal? width = null)
        {
            return string.Concat(
                "stroke=\"", GetColor(),
                "\" stroke-opacity=\"", N(Clamp(opacity, 0m, 1m)),
                "\" stroke-width=\"", N(width ?? GetLineWidth()),
                "\" vector-effect=\"non-scaling-stroke\"");
        }

        /// <summary>
        /// 填充相关的 SVG 属性串
        /// </summary>
        /// <returns></returns>
        protected string FillAttributes()
        {
            return string.Concat(
                "fill=\"", GetBackgroundColor(),
                "\" fill-opacity=\"", N(GetBackgroundOpacity()), "\"");
        }

        /// <summary>
        /// 呈现 SVG 装饰层
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="defs">defs 内容（可为空）</param>
        /// <param name="inner">SVG 内部标记</param>
        protected void RenderSvg(HtmlWriter writer, string defs, string inner)
        {
            writer.Write("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100%\" height=\"100%\" viewBox=\"");
            writer.Write(ViewBox);
            writer.Write("\" preserveAspectRatio=\"none\" aria-hidden=\"true\" style=\"");
            writer.Write(DecorationStyle);
            writer.Write("\">");
            if (!string.IsNullOrEmpty(defs))
            {
                writer.Write("<defs>");
                writer.Write(defs);
                writer.Write("</defs>");
            }
            writer.Write(inner);
            writer.Write("</svg>");
        }

        /// <summary>
        /// 呈现装饰层（子类实现）
        /// </summary>
        /// <param name="writer"></param>
        protected abstract void RenderDecoration(HtmlWriter writer);

        /// <summary>
        /// 装饰层之上的前景装饰（如标题栏），默认无
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderForeground(HtmlWriter writer)
        {
        }

        /// <summary>
        /// 内容槽的附加样式（子类可扩展，如标题栏款的上内边距）
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void PrepareContentStyle(HtmlWriter writer)
        {
            if (!string.IsNullOrEmpty(ContentPadding) && LENGTH_PATTERN.IsMatch(ContentPadding))
            {
                writer.AddStyleAttribute(HtmlStyle.Padding, ContentPadding);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);

            PrepareLayoutStyle();
        }

        /// <summary>
        /// 整宽整高（填满上级容器）
        /// </summary>
        private void PrepareLayoutStyle()
        {
            if (layoutPrepared)
            {
                return;
            }
            layoutPrepared = true;

            AddStyle(HtmlStyle.Width, "100%");
            AddStyle(HtmlStyle.Height, "100%");
            AddStyle(HtmlStyle.Position, "relative");
            AddStyle(HtmlStyle.Overflow, "hidden");
            AddStyle("box-sizing", "border-box");
            // 避免作为 flex 子项时被内容撑破
            AddStyle("min-width", "0");
            AddStyle("min-height", "0");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            RenderDecoration(writer);
            RenderForeground(writer);

            // 内容槽：位于装饰层之上，承载子控件与直接内容
            writer.AddStyleAttribute(HtmlStyle.Position, "relative");
            writer.AddStyleAttribute(HtmlStyle.ZIndex, "1");
            writer.AddStyleAttribute(HtmlStyle.Width, "100%");
            writer.AddStyleAttribute(HtmlStyle.Height, "100%");
            writer.AddStyleAttribute("box-sizing", "border-box");
            PrepareContentStyle(writer);
            writer.RenderBeginTag(HtmlTag.Div);
            try
            {
                base.RenderChildren(writer);
            }
            finally
            {
                writer.RenderEndTag();
            }
        }

        /// <summary>
        /// 颜色校验（非法值回退默认）
        /// </summary>
        /// <param name="value"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        protected static string ValidateColor(string value, string defaultValue)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return defaultValue;
            }

            string trimmed = value.Trim();
            if (!COLOR_PATTERN.IsMatch(trimmed))
            {
                return defaultValue;
            }
            return trimmed;
        }

        /// <summary>
        /// 数值收敛到区间
        /// </summary>
        /// <param name="value"></param>
        /// <param name="minimum"></param>
        /// <param name="maximum"></param>
        /// <returns></returns>
        private static decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
            {
                return minimum;
            }
            if (value > maximum)
            {
                return maximum;
            }
            return value;
        }
    }
}
