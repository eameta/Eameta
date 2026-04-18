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

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public enum UsualBfield
    {
        /// <summary>
        /// 子节点数
        /// </summary>
        ChildCount,
        /// <summary>
        /// 当前
        /// </summary>
        Current,
        /// <summary>
        /// 自身及后代
        /// </summary>
        Descendant,
        /// <summary>
        /// 标识
        /// </summary>
        Id,
        /// <summary>
        /// 整数标识
        /// </summary>
        IntId,
        /// <summary>
        /// 层级
        /// </summary>
        Level,
        /// <summary>
        /// 名称
        /// </summary>
        Name,
        /// <summary>
        /// 父节点
        /// </summary>
        Parent,
        /// <summary>
        /// 树编码
        /// </summary>
        Treecode
    }
}
