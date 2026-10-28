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
    /// 装饰边框面板（渐变圆角框）
    /// </summary>
    /// <remarks>
    /// 圆角矩形，描边使用左上到右下的对角线性渐变（亮—淡—半亮）。
    /// 渐变的 id 由控件实例派生，同一页面内多个同款控件不会互相串色。
    /// </remarks>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Deco))]
    [GuidAttribute("8f84b921-a0a1-41db-8195-2e136e373749")] //21b9848fa1a0db4181952e136e373749
    public sealed class DecoGradientPanel : AbstractDecoPanel
    {
        /// <summary>
        /// 默认圆角半径
        /// </summary>
        public const decimal DEFAULT_RADIUS = 10m;

        /// <summary>
        /// 圆角半径（默认 10）
        /// </summary>
        public decimal Radius
        {
            get;
            set;
        } = DEFAULT_RADIUS;

        /// <summary>
        /// 取圆角半径
        /// </summary>
        /// <returns></returns>
        private decimal GetRadius()
        {
            decimal maximum = DESIGN_HEIGHT / 2m;
            if (Radius < 0m)
            {
                return DEFAULT_RADIUS;
            }
            return Radius > maximum ? maximum : Radius;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderDecoration(HtmlWriter writer)
        {
            string color = GetColor();
            string gradientId = string.Concat("ea-deco-gradient-", UniqueToken);

            string defs = string.Concat(
                "<linearGradient id=\"", gradientId, "\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\">",
                "<stop offset=\"0\" stop-color=\"", color, "\"/>",
                "<stop offset=\"0.5\" stop-color=\"", color, "\" stop-opacity=\"0.08\"/>",
                "<stop offset=\"1\" stop-color=\"", color, "\" stop-opacity=\"0.6\"/>",
                "</linearGradient>");

            string rect = string.Concat(
                "<rect x=\"0.75\" y=\"0.75\" width=\"", N(DESIGN_WIDTH - 1.5m),
                "\" height=\"", N(DESIGN_HEIGHT - 1.5m),
                "\" rx=\"", N(GetRadius()),
                "\" ", FillAttributes(), " stroke=\"url(#", gradientId,
                ")\" stroke-width=\"", N(GetLineWidth()),
                "\" vector-effect=\"non-scaling-stroke\"/>");

            RenderSvg(writer, defs, rect);
        }
    }
}
