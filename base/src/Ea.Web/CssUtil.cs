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

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public static class CssUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="css1"></param>
        /// <param name="css2"></param>
        /// <returns></returns>
        public static string JoinName(string css1, string css2)
        {
            if (string.IsNullOrWhiteSpace(css1))
            {
                return css2?.Trim();
            }
            else if (string.IsNullOrWhiteSpace(css2))
            {
                return css1?.Trim();
            }
            return string.Concat(css1.Trim(), " ", css2.Trim());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="style1"></param>
        /// <param name="style2"></param>
        /// <returns></returns>
        public static string JoinStyle(string style1, string style2)
        {
            if (string.IsNullOrWhiteSpace(style1))
            {
                return style2?.Trim();
            }
            else if (string.IsNullOrWhiteSpace(style2))
            {
                return style1?.Trim();
            }

            style1 = style1.Trim();
            if (style1.EndsWith(';'))
            {
                return string.Concat(style1.Trim(), style2.Trim());
            }
            else
            {
                return string.Concat(style1.Trim(), ";", style2.Trim());
            }
        }
    }
}
