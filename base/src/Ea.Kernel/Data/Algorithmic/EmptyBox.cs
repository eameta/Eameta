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

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EmptyBox: IBox
    {
        BoxEdgePosition boxEdgePosition;

        int IBox.Colspan
        {
            get { return 1; }
        }

        int IBox.Rowspan
        {
            get { return 1; }
        }

        BoxRowControlling IBox.RowControlling
        {
            get { return BoxRowControlling.Default; }
        }

        bool IBox.FirstColumn
        {
            get { return false; }
        }

        BoxEdgePosition IBox.EdgePosition
        {
            get { return boxEdgePosition; }
            set { boxEdgePosition = value; }
        }
    }
}
