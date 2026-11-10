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
    /// 摘要片段相对状态表的变更状态（决定落库动作）
    /// </summary>
    public enum DigestSectionChangeStatus
    {
        /// <summary>
        /// 无变化
        /// </summary>
        Normal,

        /// <summary>
        /// 需要更新
        /// </summary>
        Changed,

        /// <summary>
        /// 需要新增
        /// </summary>
        New
    }
}
