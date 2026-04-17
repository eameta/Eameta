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
    /// 元数据存储类型
    /// </summary>
    public enum MetaStoreType
    {
        /// <summary>
        /// 空（用于暂时未确定元数据存储类型的情况）
        /// </summary>
        None = 0,
        /// <summary>
        /// 基础级
        /// </summary>
        Basic = 1,
        /// <summary>
        /// 行业级
        /// </summary>
        Special = 2,
        /// <summary>
        /// 实施级（存储实施期二次开发功能的元数据）
        /// </summary>
        Implement = 3
    }
}
