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

namespace Ea.Confluences
{
    /// <summary>
    /// 聚合方式
    /// </summary>
    public enum ConvergingType
    {
        /// <summary>
        /// 合计
        /// </summary>
        Sum,

        /// <summary>
        /// 平均
        /// </summary>
        Avg,

        /// <summary>
        /// 最小
        /// </summary>
        Min,

        /// <summary>
        /// 最大
        /// </summary>
        Max,

        /// <summary>
        /// 计数（COUNT(*)，与平台 CountExpression 一致，不支持按字段计数）
        /// </summary>
        Count
    }
}
