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

using Ea.UI;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class BgCssNameUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="colorType"></param>
        /// <returns></returns>
        public static BgCssName GetCssName(ColorType colorType)
        {
            switch (colorType)
            {
                case ColorType.Danger:
                    return BgCssName.BgDanger;

                case ColorType.Dark:
                    return BgCssName.BgDark;

                case ColorType.Info:
                    return BgCssName.BgInfo;

                case ColorType.Light:
                    return BgCssName.BgLight;

                case ColorType.Primary:
                    return BgCssName.BgPrimary;

                case ColorType.Secondary:
                    return BgCssName.BgSecondary;

                case ColorType.Success:
                    return BgCssName.BgSuccess;

                case ColorType.Warning:
                    return BgCssName.BgWarning;

                default:
                    return BgCssName.BgSecondary;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="colorType"></param>
        /// <returns></returns>
        public static BgCssName GetTextCssName(ColorType colorType)
        {
            switch (colorType)
            {
                case ColorType.Danger:
                    return BgCssName.TextBgDanger;

                case ColorType.Dark:
                    return BgCssName.TextBgDark;

                case ColorType.Info:
                    return BgCssName.TextBgInfo;

                case ColorType.Light:
                    return BgCssName.TextBgLight;

                case ColorType.Primary:
                    return BgCssName.TextBgPrimary;

                case ColorType.Secondary:
                    return BgCssName.TextBgSecondary;

                case ColorType.Success:
                    return BgCssName.TextBgSuccess;

                case ColorType.Warning:
                    return BgCssName.TextBgWarning;

                default:
                    return BgCssName.TextBgSecondary;
            }
        }
    }
}
