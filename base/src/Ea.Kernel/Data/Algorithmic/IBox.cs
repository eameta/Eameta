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
    /// 可使用矩阵式分配的对象应实现的接口
    /// </summary>
    public interface IBox
    {
        /// <summary>
        /// 列跨度
        /// </summary>
        int Colspan
        {
            get;
        }

        /// <summary>
        /// 行跨度
        /// </summary>
        int Rowspan
        {
            get;
        }

        /// <summary>
        /// 行控制方式
        /// </summary>
        BoxRowControlling RowControlling
        {
            get;
        }

        /// <summary>
        /// 是否必须位于首列
        /// </summary>
        bool FirstColumn
        {
            get;
        }

        /// <summary>
        /// 边缘位置类型（获取分配后的返回值来使用）
        /// </summary>
        BoxEdgePosition EdgePosition
        {
            get;
            set;
        }
    }
}
