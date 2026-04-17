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
