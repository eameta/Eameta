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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 动作限制方式
    /// </summary>
    public enum ActionLimitType
    {
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 防抖（指定时间内重复发生的动作被忽略，只执行最后一次）
        /// </summary>
        Debounce,
        /// <summary>
        /// 限流（估计时间间隔内，只执行相同动作一次）
        /// </summary>
        Throttling
    }
}
