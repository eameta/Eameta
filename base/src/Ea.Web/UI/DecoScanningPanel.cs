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
using System.Globalization;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 装饰边框面板（动态扫描圆角框）
    /// </summary>
    /// <remarks>
    /// 圆角弱底框 + 沿周长流动的描边光段。光段用 pathLength="100" 把周长归一化，
    /// 因此 stroke-dasharray / stroke-dashoffset 的取值与容器实际尺寸无关，任意尺寸下动画速率一致。
    /// </remarks>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Deco))]
    [GuidAttribute("38db0a10-af17-4c80-881a-1ddf8d51743b")] //100adb3817af804c881a1ddf8d51743b
    public sealed class DecoScanningPanel : AbstractDecoPanel
    {
        /// <summary>
        /// 默认圆角半径
        /// </summary>
        public const decimal DEFAULT_RADIUS = 4m;

        /// <summary>
        /// 默认扫描周期（秒）
        /// </summary>
        public const decimal DEFAULT_SCAN_DURATION = 4m;

        /// <summary>
        /// 默认光段长度（占周长的百分比，0~100）
        /// </summary>
        public const decimal DEFAULT_SCAN_LENGTH = 18m;

        /// <summary>
        /// 
        /// </summary>
        public DecoScanningPanel()
        {
            LineWidth = 1m;
        }

        /// <summary>
        /// 圆角半径（默认 4）
        /// </summary>
        public decimal Radius
        {
            get;
            set;
        } = DEFAULT_RADIUS;

        /// <summary>
        /// 扫描周期（秒，默认 4）
        /// </summary>
        public decimal ScanDuration
        {
            get;
            set;
        } = DEFAULT_SCAN_DURATION;

        /// <summary>
        /// 光段长度（占周长百分比，默认 18）
        /// </summary>
        public decimal ScanLength
        {
            get;
            set;
        } = DEFAULT_SCAN_LENGTH;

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
        /// 取扫描周期（秒）
        /// </summary>
        /// <returns></returns>
        private decimal GetScanDuration()
        {
            if (ScanDuration <= 0m)
            {
                return DEFAULT_SCAN_DURATION;
            }
            return ScanDuration;
        }

        /// <summary>
        /// 取光段长度（归一化到 1~99）
        /// </summary>
        /// <returns></returns>
        private decimal GetScanLength()
        {
            if (ScanLength <= 0m)
            {
                return DEFAULT_SCAN_LENGTH;
            }
            return ScanLength > 99m ? 99m : ScanLength;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderDecoration(HtmlWriter writer)
        {
            string radius = N(GetRadius());

            string background = string.Concat(
                "<rect x=\"0.5\" y=\"0.5\" width=\"", N(DESIGN_WIDTH - 1),
                "\" height=\"", N(DESIGN_HEIGHT - 1),
                "\" rx=\"", radius, "\" ", FillAttributes(), " ", StrokeAttributes(0.2m), "/>");

            string length = N(GetScanLength());
            string remain = N(100m - GetScanLength());
            string duration = GetScanDuration().ToString("0.###", CultureInfo.InvariantCulture);

            string scanning = string.Concat(
                "<rect x=\"0.5\" y=\"0.5\" width=\"", N(DESIGN_WIDTH - 1),
                "\" height=\"", N(DESIGN_HEIGHT - 1),
                "\" rx=\"", radius, "\" fill=\"none\" stroke=\"", GetColor(),
                "\" stroke-width=\"", N(GetLineWidth() * 2m),
                "\" vector-effect=\"non-scaling-stroke\"",
                " pathLength=\"100\" stroke-dasharray=\"", length, " ", remain, "\">",
                "<animate attributeName=\"stroke-dashoffset\" values=\"0;-100\" dur=\"", duration,
                "s\" repeatCount=\"indefinite\"/>",
                "</rect>");

            RenderSvg(writer, null, string.Concat(background, scanning));
        }
    }
}
