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
    /// 层叠数据资源创建方式
    /// </summary>
    public enum DataResourceCreatingType
    {
        /// <summary>
        /// 不创建，直接使用父级数据资源（默认值）
        /// </summary>
        None,
        /// <summary>
        /// 继承式创建（用于本级有新数据提供的情况）
        /// </summary>
        Inherit,
        /// <summary>
        /// 继承式创建并清除多数据项（用于排除父级多数据项的干扰）
        /// </summary>
        InheritClearMulti,
        /// <summary>
        /// 继承式创建并展平多数据项（一般仅用于重复式控件）
        /// </summary>
        InheritFlatten
    }
}
