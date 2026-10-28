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

namespace Ea.Meta
{
    /// <summary>
    /// 元数据项搜索深度
    /// </summary>
    public enum MetaSearchDepth
    {
        /// <summary>
        /// 自身
        /// </summary>
        Self,
        /// <summary>
        /// 自身以及直接子节点
        /// </summary>
        Children,
        /// <summary>
        /// 自身以及直接或间接下级节点
        /// </summary>
        Descendant
    }
}
