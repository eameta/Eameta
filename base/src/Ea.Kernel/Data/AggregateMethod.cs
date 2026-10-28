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
    /// 规约方式Reduction
    /// </summary>
    public enum AggregateMethod
    {
        /// <summary>
        /// 不聚合
        /// </summary>
        None,
        /// <summary>
        /// 计数
        /// </summary>
        Count,
        /// <summary>
        /// 求和
        /// </summary>
        Sum,
        /// <summary>
        /// 平均值
        /// </summary>
        Average,
        /// <summary>
        /// 最大值
        /// </summary>
        Max,
        /// <summary>
        /// 最小值
        /// </summary>
        Min,
        /// <summary>
        /// 哈希指纹（用于感知子表的变化）
        /// </summary>
        Hash,
        /// <summary>
        /// 取值（对符合条件的数据排序，取第一个数据的值）
        /// </summary>
        Fetch,
        /// <summary>
        /// 自定义聚合
        /// </summary>
        Customized
    }
}
