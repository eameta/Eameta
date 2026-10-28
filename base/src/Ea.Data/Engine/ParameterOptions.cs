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

namespace Ea.Data.Engine
{
    /// <summary>
    /// 参数选项
    /// </summary>
    internal sealed class ParameterOptions
    {
        private bool includeOrderBy = true;
        private bool includeRowSelection = true;
        private bool includeSelectList = true;

        /// <summary>
        /// 是否包含排序子句
        /// </summary>
        public bool IncludeOrderBy
        {
            get { return includeOrderBy; }
            set { includeOrderBy = value; }
        }

        /// <summary>
        /// 是否包含行选择
        /// </summary>
        public bool IncludeRowSelection
        {
            get { return includeRowSelection; }
            set { includeRowSelection = value; }
        }

        /// <summary>
        /// 是否包含选择列表
        /// </summary>
        public bool IncludeSelectList
        {
            get { return includeSelectList; }
            set { includeSelectList = value; }
        }
    }
}
