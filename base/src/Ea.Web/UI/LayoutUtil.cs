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
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class LayoutUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="col"></param>
        /// <returns></returns>
        public static LayoutCssName GetColXlCssName(int col)
        {
            switch (col)
            {
                case 1:
                    return LayoutCssName.ColXl1;
                case 2:
                    return LayoutCssName.ColXl2;
                case 3:
                    return LayoutCssName.ColXl3;
                case 4:
                    return LayoutCssName.ColXl4;
                case 5:
                    return LayoutCssName.ColXl5;
                case 6:
                    return LayoutCssName.ColXl6;
                case 7:
                    return LayoutCssName.ColXl7;
                case 8:
                    return LayoutCssName.ColXl8;
                case 9:
                    return LayoutCssName.ColXl9;
                case 10:
                    return LayoutCssName.ColXl10;
                case 11:
                    return LayoutCssName.ColXl11;
                case 12:
                    return LayoutCssName.ColXl12;

                default:
                    return LayoutCssName.ColXl12;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="col"></param>
        /// <returns></returns>
        public static LayoutCssName GetColLgCssName(int col)
        {
            switch (col)
            {
                case 1:
                    return LayoutCssName.ColLg1;
                case 2:
                    return LayoutCssName.ColLg2;
                case 3:
                    return LayoutCssName.ColLg3;
                case 4:
                    return LayoutCssName.ColLg4;
                case 5:
                    return LayoutCssName.ColLg5;
                case 6:
                    return LayoutCssName.ColLg6;
                case 7:
                    return LayoutCssName.ColLg7;
                case 8:
                    return LayoutCssName.ColLg8;
                case 9:
                    return LayoutCssName.ColLg9;
                case 10:
                    return LayoutCssName.ColLg10;
                case 11:
                    return LayoutCssName.ColLg11;
                case 12:
                    return LayoutCssName.ColLg12;

                default:
                    return LayoutCssName.ColLg12;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="col"></param>
        /// <returns></returns>
        public static LayoutCssName GetColMdCssName(int col)
        {
            switch (col)
            {
                case 1:
                    return LayoutCssName.ColMd1;
                case 2:
                    return LayoutCssName.ColMd2;
                case 3:
                    return LayoutCssName.ColMd3;
                case 4:
                    return LayoutCssName.ColMd4;
                case 5:
                    return LayoutCssName.ColMd5;
                case 6:
                    return LayoutCssName.ColMd6;
                case 7:
                    return LayoutCssName.ColMd7;
                case 8:
                    return LayoutCssName.ColMd8;
                case 9:
                    return LayoutCssName.ColMd9;
                case 10:
                    return LayoutCssName.ColMd10;
                case 11:
                    return LayoutCssName.ColMd11;
                case 12:
                    return LayoutCssName.ColMd12;

                default:
                    return LayoutCssName.ColMd12;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="col"></param>
        /// <returns></returns>
        public static LayoutCssName GetColSmCssName(int col)
        {
            switch (col)
            {
                case 1:
                    return LayoutCssName.ColSm1;
                case 2:
                    return LayoutCssName.ColSm2;
                case 3:
                    return LayoutCssName.ColSm3;
                case 4:
                    return LayoutCssName.ColSm4;
                case 5:
                    return LayoutCssName.ColSm5;
                case 6:
                    return LayoutCssName.ColSm6;
                case 7:
                    return LayoutCssName.ColSm7;
                case 8:
                    return LayoutCssName.ColSm8;
                case 9:
                    return LayoutCssName.ColSm9;
                case 10:
                    return LayoutCssName.ColSm10;
                case 11:
                    return LayoutCssName.ColSm11;
                case 12:
                    return LayoutCssName.ColSm12;

                default:
                    return LayoutCssName.ColSm12;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="colspanXl"></param>
        /// <param name="colspanLg"></param>
        /// <param name="colspanMd"></param>
        /// <param name="colspanSm"></param>
        public static void CalculateMediaCols(int colspanXl, out int colspanLg, out int colspanMd, out int colspanSm)
        {
            switch (colspanXl)
            {
                case 1:
                    colspanLg = 2;
                    colspanMd = 4;
                    colspanSm = 6;
                    break;
                case 2:
                    colspanLg = 3;
                    colspanMd = 4;
                    colspanSm = 6;
                    break;
                case 3:
                    colspanLg = 4;
                    colspanMd = 6;
                    colspanSm = 12;
                    break;
                case 4:
                    colspanLg = 4;
                    colspanMd = 6;
                    colspanSm = 12;
                    break;
                case 5:
                    colspanLg = 6;
                    colspanMd = 6;
                    colspanSm = 12;
                    break;
                case 6:
                    colspanLg = 6;
                    colspanMd = 6;
                    colspanSm = 12;
                    break;
                case 7:
                    colspanLg = 10;
                    colspanMd = 12;
                    colspanSm = 12;
                    break;
                case 8:
                    colspanLg = 12;
                    colspanMd = 12;
                    colspanSm = 12;
                    break;
                case 9:
                    colspanLg = 12;
                    colspanMd = 12;
                    colspanSm = 12;
                    break;
                case 10:
                    colspanLg = 12;
                    colspanMd = 12;
                    colspanSm = 12;
                    break;
                case 11:
                    colspanLg = 12;
                    colspanMd = 12;
                    colspanSm = 12;
                    break;
                case 12:
                    colspanLg = 12;
                    colspanMd = 12;
                    colspanSm = 12;
                    break;

                default:
                    colspanLg = 12;
                    colspanMd = 12;
                    colspanSm = 12;
                    break;
            }
        }
    }
}
