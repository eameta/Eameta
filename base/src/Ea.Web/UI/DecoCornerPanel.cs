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
    /// 装饰边框面板（四角 L 形角标框）
    /// </summary>
    /// <remarks>
    /// 主体细框透明度很低，四角各一条 L 形亮线强化边界，属于角标强化型边框。
    /// </remarks>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Deco))]
    [GuidAttribute("4ec9c1c5-1d95-40e0-aa9c-58db25a66ce1")] //c5c1c94e951de040aa9c58db25a66ce1
    public sealed class DecoCornerPanel : AbstractDecoPanel
    {
        /// <summary>
        /// 默认角标臂长
        /// </summary>
        public const decimal DEFAULT_CORNER_SIZE = 18m;

        /// <summary>
        /// 
        /// </summary>
        public DecoCornerPanel()
        {
            LineWidth = 1m;
        }

        /// <summary>
        /// 角标臂长（默认 18）
        /// </summary>
        public decimal CornerSize
        {
            get;
            set;
        } = DEFAULT_CORNER_SIZE;

        /// <summary>
        /// 取角标臂长（收敛到合理区间，避免超出短边）
        /// </summary>
        /// <returns></returns>
        private decimal GetCorner()
        {
            decimal maximum = DESIGN_HEIGHT / 3m;
            if (CornerSize <= 0m)
            {
                return DEFAULT_CORNER_SIZE;
            }
            return CornerSize > maximum ? maximum : CornerSize;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderDecoration(HtmlWriter writer)
        {
            decimal width = DESIGN_WIDTH;
            decimal height = DESIGN_HEIGHT;
            decimal inset = 1m;
            // 角标线从内缩线起算，臂长加内缩量，保证拐点落在描边同一像素上
            decimal arm = GetCorner() + inset;
            decimal thick = GetLineWidth() * 2m;

            string background = string.Concat(
                "<rect x=\"0.5\" y=\"0.5\" width=\"", N(width - 1),
                "\" height=\"", N(height - 1),
                "\" ", FillAttributes(), " ", StrokeAttributes(0.22m), "/>");

            string left = N(inset);
            string right = N(width - inset);
            string top = N(inset);
            string bottom = N(height - inset);

            // vector-effect 不可继承，必须逐条 path 声明
            string stroke = string.Concat(
                "fill=\"none\" stroke=\"", GetColor(),
                "\" stroke-width=\"", N(thick),
                "\" vector-effect=\"non-scaling-stroke\"");

            string corners = string.Concat(
                "<path d=\"M", left, " ", N(arm), "V", top, "H", N(arm), "\" ", stroke, "/>",
                "<path d=\"M", right, " ", N(arm), "V", top, "H", N(width - arm), "\" ", stroke, "/>",
                "<path d=\"M", left, " ", N(height - arm), "V", bottom, "H", N(arm), "\" ", stroke, "/>",
                "<path d=\"M", right, " ", N(height - arm), "V", bottom, "H", N(width - arm), "\" ", stroke, "/>");

            RenderSvg(writer, null, string.Concat(background, corners));
        }
    }
}
