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

using Ea.Net;
using Ea.Xml;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 装饰边框面板（标题栏款）
    /// </summary>
    /// <remarks>
    /// 圆角弱描边外框 + 顶部标题栏（底色块、下方分割线、左侧竖条、右上虚线，全部由 SVG 绘制）+ 标题文本。
    /// 标题文本用 HTML 元素呈现，其定位按同一 viewBox 基准换算成百分比，与 SVG 标题栏保持对齐。
    /// </remarks>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Deco))]
    [GuidAttribute("5fb76b43-10fb-4083-92aa-cb95206bde2d")] //436bb75ffb10834092aacb95206bde2d
    public sealed class DecoTitlePanel : AbstractDecoPanel
    {
        /// <summary>
        /// 默认标题栏高度（像素）
        /// </summary>
        public const int DEFAULT_TITLE_HEIGHT = 32;

        /// <summary>
        /// 标题文本区右侧预留宽度（viewBox 用户单位，右上虚线的起点）
        /// </summary>
        public const int TITLE_TEXT_RIGHT_SPACE = 50;

        /// <summary>
        /// 默认标题颜色
        /// </summary>
        public const string DEFAULT_TITLE_COLOR = "#e6f7ff";

        /// <summary>
        /// 
        /// </summary>
        public DecoTitlePanel()
        {
            LineWidth = 1m;
        }

        /// <summary>
        /// 标题
        /// </summary>
        [XmlIgnoreValue("")]
        public string Title
        {
            get;
            set;
        }

        /// <summary>
        /// 标题栏高度（像素，默认 32）
        /// </summary>
        public int TitleHeight
        {
            get;
            set;
        } = DEFAULT_TITLE_HEIGHT;

        /// <summary>
        /// 标题字号（像素，默认 16）
        /// </summary>
        public decimal TitleFontSize
        {
            get;
            set;
        } = 16m;

        /// <summary>
        /// 标题颜色（空值取默认 #e6f7ff）
        /// </summary>
        [XmlIgnoreValue("")]
        public string TitleColor
        {
            get;
            set;
        }

        /// <summary>
        /// 取标题栏高度（收敛到 0~200）
        /// </summary>
        /// <returns></returns>
        private int GetTitleHeight()
        {
            if (TitleHeight <= 0)
            {
                return DEFAULT_TITLE_HEIGHT;
            }
            return TitleHeight > 200 ? 200 : TitleHeight;
        }

        /// <summary>
        /// 取标题颜色
        /// </summary>
        /// <returns></returns>
        private string GetTitleColor()
        {
            return ValidateColor(TitleColor, DEFAULT_TITLE_COLOR);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderDecoration(HtmlWriter writer)
        {
            decimal width = DESIGN_WIDTH;
            decimal height = DESIGN_HEIGHT;
            int titleHeight = GetTitleHeight();
            string color = GetColor();

            // 外框（圆角、深色半透明填充、弱描边）
            string outline = string.Concat(
                "<rect x=\"0.5\" y=\"0.5\" width=\"", N(width - 1),
                "\" height=\"", N(height - 1),
                "\" rx=\"3\" ", FillAttributes(), " ", StrokeAttributes(0.25m), "/>");

            // 标题栏底色
            string titleBackground = string.Concat(
                "<rect x=\"0.5\" y=\"0.5\" width=\"", N(width - 1),
                "\" height=\"", N(titleHeight),
                "\" fill=\"", color, "\" fill-opacity=\"0.12\"/>");

            // 标题栏下分割线
            string separator = string.Concat(
                "<path d=\"M0.5 ", N(titleHeight), "H", N(width - 0.5m),
                "\" fill=\"none\" stroke=\"", color,
                "\" stroke-width=\"", N(GetLineWidth()),
                "\" stroke-opacity=\"0.45\" vector-effect=\"non-scaling-stroke\"/>");

            // 左侧竖条（标题栏强调色块）
            string bar = string.Concat(
                "<rect x=\"0.5\" y=\"0.5\" width=\"4\" height=\"", N(titleHeight),
                "\" fill=\"", color, "\"/>");

            // 右上虚线（起点与标题文本区右边界对齐）
            string dashed = string.Concat(
                "<path d=\"M", N(width - TITLE_TEXT_RIGHT_SPACE), " ", N(titleHeight / 2m),
                "h36\" fill=\"none\" stroke=\"", color,
                "\" stroke-width=\"2\" stroke-dasharray=\"6 4\" vector-effect=\"non-scaling-stroke\"/>");

            RenderSvg(writer, null, string.Concat(outline, titleBackground, separator, bar, dashed));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderForeground(HtmlWriter writer)
        {
            // 标题栏的装饰（底色块、分割线、左竖条、右上虚线）全部由 SVG 绘制，
            // 这里只呈现标题文本，定位按同一 viewBox 基准换算成百分比，保证与 SVG 标题栏对齐。
            decimal heightPercent = GetTitleHeight() * 100m / DESIGN_HEIGHT;
            //decimal rightPercent = TITLE_TEXT_RIGHT_SPACE * 100m / DESIGN_WIDTH;

            writer.AddStyleAttribute("position", "absolute");
            writer.AddStyleAttribute("left", "0");
            writer.AddStyleAttribute("top", "0");
            //writer.AddStyleAttribute("right", string.Concat(N(rightPercent), "%"));
            writer.AddStyleAttribute("left", "0");
            writer.AddStyleAttribute(HtmlStyle.Height, string.Concat(N(heightPercent), "%"));
            writer.AddStyleAttribute(HtmlStyle.PaddingLeft, "12px");
            writer.AddStyleAttribute("box-sizing", "border-box");
            writer.AddStyleAttribute("display", "flex");
            writer.AddStyleAttribute("align-items", "center");
            writer.AddStyleAttribute(HtmlStyle.FontSize, string.Concat(N(TitleFontSize <= 0 ? 16m : TitleFontSize), "px"));
            writer.AddStyleAttribute(HtmlStyle.Color, GetTitleColor());
            writer.AddStyleAttribute("white-space", "nowrap");
            writer.AddStyleAttribute("overflow", "hidden");
            writer.AddStyleAttribute("pointer-events", "none");
            writer.RenderBeginTag(HtmlTag.Div);
            if (!string.IsNullOrEmpty(Title))
            {
                HttpUtil.HtmlEncode(Title, writer);
            }
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void PrepareContentStyle(HtmlWriter writer)
        {
            base.PrepareContentStyle(writer);
            // 内容避让标题栏：这里用固定像素，SVG 标题栏高度（viewBox 用户单位）会随纵向拉伸变化，
            // 两者仅在面板尺寸接近设计基准（300x200）时完全一致；面板被纵向放得很大时，
            // 内容区上边界会略高于 SVG 标题栏下缘。
            writer.AddStyleAttribute(HtmlStyle.PaddingTop, string.Concat(GetTitleHeight().ToString(CultureInfo.InvariantCulture), "px"));
        }
    }
}
