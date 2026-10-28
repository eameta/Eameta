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

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [Flags]
    public enum DataControlTargets
    {
        /// <summary>
        /// 
        /// </summary>
        None = 0,
        /// <summary>
        /// 查看
        /// </summary>
        View = 0x1,
        /// <summary>
        /// 编辑
        /// </summary>
        Edit = 0x2,
        /// <summary>
        /// 其它（非查看和编辑）
        /// </summary>
        Other = 0x4,
        /// <summary>
        /// 全部
        /// </summary>
        All = View | Edit | Other
    }
}
