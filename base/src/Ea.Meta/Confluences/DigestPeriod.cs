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
    /// 摘要周期
    /// </summary>
    public enum DigestPeriod
    {
        /// <summary>
        /// 日
        /// </summary>
        Day,

        /// <summary>
        /// 周（以周日为周起点）
        /// </summary>
        Week,

        /// <summary>
        /// 月
        /// </summary>
        Month,

        /// <summary>
        /// 季
        /// </summary>
        Quarter,

        /// <summary>
        /// 年
        /// </summary>
        Year
    }
}
