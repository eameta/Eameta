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
using System.Linq;
using System.Text;

namespace Ea.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class Grid12Util
    {
        /// <summary>
        /// 12网格的列数
        /// </summary>
        public const int COLUMN_COUNT = 12;

        /// <summary>
        /// 在行内追加一个列跨度，返回新的行内已用格数
        /// </summary>
        /// <param name="usedColspan">行内已用格数</param>
        /// <param name="colspan">要追加的列跨度</param>
        /// <returns>追加后的行内已用格数（本行放不下时另起一行，即返回 colspan）</returns>
        public static int AdvanceLineColspan(int usedColspan, int colspan)
        {
            if (colspan >= COLUMN_COUNT)
            {
                // 独占整行
                return COLUMN_COUNT;
            }
            if (usedColspan < 0)
            {
                usedColspan = 0;
            }
            if (usedColspan + colspan > COLUMN_COUNT)
            {
                // 本行放不下，换行
                return colspan;
            }
            return usedColspan + colspan;
        }

        /// <summary>
        /// 获取填满本行剩余空间的列跨度
        /// </summary>
        /// <param name="usedColspan">行内已用格数</param>
        /// <returns>填充跨度（0表示本行已满，无需填充）</returns>
        public static int GetFillerColspan(int usedColspan)
        {
            int filler = COLUMN_COUNT - Math.Max(0, usedColspan);
            return filler > 0 ? filler : 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid12Colspan"></param>
        /// <returns></returns>
        public static int GetColspan(Grid12Colspan grid12Colspan)
        {
            switch (grid12Colspan)
            {
                case Grid12Colspan.Full:
                    return 12;

                case Grid12Colspan.Half:
                    return 6;

                case Grid12Colspan.Four:
                    return 4;

                case Grid12Colspan.Three:
                    return 3;

                case Grid12Colspan.Two:
                    return 2;

                default:
                    return 6;
            }
        }
    }
}
