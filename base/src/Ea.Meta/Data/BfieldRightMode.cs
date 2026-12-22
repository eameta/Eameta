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
    /// 字段授权模式
    /// </summary>
    public enum BfieldRightMode
    {
        /// <summary>
        /// 无（不启用字段授权）
        /// </summary>
        None = 0,

        /// <summary>
        /// 独立授权（在角色授权中按字段单独授予读、新增、修改权限）
        /// </summary>
        Independent = 1,

        /// <summary>
        /// 条件授权（按查询、新增、修改三个静态条件判断权限）
        /// </summary>
        Conditional = 2
    }
}
