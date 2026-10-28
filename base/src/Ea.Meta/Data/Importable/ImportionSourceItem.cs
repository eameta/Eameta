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

namespace Ea.Data.Importable
{
    /// <summary>
    /// 实际导入时的导入项信息（如：位置等）
    /// </summary>
    public sealed class ImportionSourceItem
    {
        /// <summary>
        /// 项名
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 索引位置
        /// </summary>
        public int Index
        {
            get;
            set;
        }

        /// <summary>
        /// 列跨度（针对动态列而言）
        /// </summary>
        public int Colspan
        {
            get;
            set;
        }
    }
}
