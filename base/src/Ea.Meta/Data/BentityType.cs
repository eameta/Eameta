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

namespace Ea.Data
{
    /// <summary>
    /// 表单类型
    /// </summary>
    public enum BentityType
    {
        /// <summary>
        /// 普通表
        /// </summary>
        Normal,
        /// <summary>
        /// 树形表
        /// </summary>
        Tree,
        /// <summary>
        /// 字典表（即整数标识表）
        /// </summary>
        IntId,
        /// <summary>
        /// 无标识表
        /// </summary>
        WithoutId,
        /// <summary>
        /// 摘要表
        /// </summary>
        Digest,
        /// <summary>
        /// 自动（表和数据皆为自动产生，如：多级分类的展开表）
        /// </summary>
        Automatic,
        /// <summary>
        /// 视图
        /// </summary>
        View
    }
}
