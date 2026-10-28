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
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 装饰边框面板（双层角块框）
    /// </summary>
    /// <remarks>
    /// 内外两层矩形之间留 GapSize 间隙，四角各一个实心小方块强化模块边界。
    /// </remarks>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Deco))]
    [GuidAttribute("200f5110-3d29-4864-baa0-00f5553b5d15")] //10510f20293d6448baa000f5553b5d15
    public sealed class DecoDoublePanel : AbstractDecoPanel
    {
        /// <summary>
        /// 默认双层间隙
        /// </summary>
        public const decimal DEFAULT_GAP_SIZE = 4.5m;

        /// <summary>
        /// 内外层间隙（默认 4.5）
        /// </summary>
        public decimal GapSize
        {
            get;
            set;
        } = DEFAULT_GAP_SIZE;

        /// <summary>
        /// 取内外层间隙
        /// </summary>
        /// <returns></returns>
        private decimal GetGap()
        {
            decimal maximum = DESIGN_HEIGHT / 8m;
            if (GapSize <= 0m)
            {
                return DEFAULT_GAP_SIZE;
            }
            return GapSize > maximum ? maximum : GapSize;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderDecoration(HtmlWriter writer)
        {
            decimal width = DESIGN_WIDTH;
            decimal height = DESIGN_HEIGHT;
            decimal gap = GetGap();
            string color = GetColor();

            string outer = string.Concat(
                "<rect x=\"0.75\" y=\"0.75\" width=\"", N(width - 1.5m),
                "\" height=\"", N(height - 1.5m),
                "\" fill=\"none\" ", StrokeAttributes(0.6m), "/>");

            string inner = string.Concat(
                "<rect x=\"", N(gap), "\" y=\"", N(gap),
                "\" width=\"", N(width - gap * 2m),
                "\" height=\"", N(height - gap * 2m),
                "\" ", FillAttributes(), " ", StrokeAttributes(0.25m, GetLineWidth() * 0.67m), "/>");

            string cornerSize = N(gap);
            string right = N(width - gap);
            string bottom = N(height - gap);
            string corners = string.Concat(
                "<rect x=\"0\" y=\"0\" width=\"", cornerSize, "\" height=\"", cornerSize, "\" fill=\"", color, "\"/>",
                "<rect x=\"", right, "\" y=\"0\" width=\"", cornerSize, "\" height=\"", cornerSize, "\" fill=\"", color, "\"/>",
                "<rect x=\"0\" y=\"", bottom, "\" width=\"", cornerSize, "\" height=\"", cornerSize, "\" fill=\"", color, "\"/>",
                "<rect x=\"", right, "\" y=\"", bottom, "\" width=\"", cornerSize, "\" height=\"", cornerSize, "\" fill=\"", color, "\"/>");

            RenderSvg(writer, null, string.Concat(outer, inner, corners));
        }
    }
}
