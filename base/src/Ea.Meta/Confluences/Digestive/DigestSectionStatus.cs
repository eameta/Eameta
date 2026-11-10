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

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要片段的状态。
    /// 数值与源系统一致（0/10/20），便于状态表跨系统迁移。
    /// </summary>
    public enum DigestSectionStatus
    {
        /// <summary>
        /// 初始（从未计算）
        /// </summary>
        Initial = 0,

        /// <summary>
        /// 脏（需要重算）
        /// </summary>
        Dirty = 10,

        /// <summary>
        /// 有效（已计算且数据未再变更）
        /// </summary>
        Valid = 20
    }
}
