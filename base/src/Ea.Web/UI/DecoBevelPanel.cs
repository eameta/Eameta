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
    /// 装饰边框面板（四角斜切科技框）
    /// </summary>
    /// <remarks>
    /// 四角各切掉 BevelSize，闭合 path 描边；上下各一条加粗高亮短线形成呼应。
    /// </remarks>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Deco))]
    [GuidAttribute("c7c53e79-5bfd-4e74-b780-0cc1106c6769")] //793ec5c7fd5b744eb7800cc1106c6769
    public sealed class DecoBevelPanel : AbstractDecoPanel
    {
        /// <summary>
        /// 默认切角尺寸
        /// </summary>
        public const decimal DEFAULT_BEVEL_SIZE = 14m;

        /// <summary>
        /// 切角尺寸（默认 14）
        /// </summary>
        public decimal BevelSize
        {
            get;
            set;
        } = DEFAULT_BEVEL_SIZE;

        /// <summary>
        /// 取切角尺寸（收敛到合理区间，避免 path 自交）
        /// </summary>
        /// <returns></returns>
        private decimal GetBevel()
        {
            decimal maximum = DESIGN_HEIGHT / 3m;
            if (BevelSize <= 0m)
            {
                return DEFAULT_BEVEL_SIZE;
            }
            return BevelSize > maximum ? maximum : BevelSize;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderDecoration(HtmlWriter writer)
        {
            decimal bevel = GetBevel();
            decimal width = DESIGN_WIDTH;
            decimal height = DESIGN_HEIGHT;
            decimal inset = 0.75m;
            decimal thick = GetLineWidth() * 2.2m;

            string outline = string.Concat(
                "M", N(bevel + inset), " ", N(inset),
                "H", N(width - bevel - inset),
                "L", N(width - inset), " ", N(bevel + inset),
                "V", N(height - bevel - inset),
                "L", N(width - bevel - inset), " ", N(height - inset),
                "H", N(bevel + inset),
                "L", N(inset), " ", N(height - bevel - inset),
                "V", N(bevel + inset), "Z");

            string top = string.Concat(
                "M", N(width * 0.3m), " ", N(inset + 0.9m),
                "H", N(width * 0.7m));

            string bottom = string.Concat(
                "M", N(width * 0.42m), " ", N(height - inset - 0.9m),
                "H", N(width * 0.58m));

            RenderSvg(writer, null, string.Concat(
                "<path d=\"", outline, "\" ", FillAttributes(), " ", StrokeAttributes(0.75m), "/>",
                "<path d=\"", top, "\" stroke=\"", GetColor(),
                "\" stroke-width=\"", N(thick), "\" vector-effect=\"non-scaling-stroke\"/>",
                "<path d=\"", bottom, "\" stroke=\"", GetColor(),
                "\" stroke-width=\"", N(thick), "\" vector-effect=\"non-scaling-stroke\"/>"));
        }
    }
}
