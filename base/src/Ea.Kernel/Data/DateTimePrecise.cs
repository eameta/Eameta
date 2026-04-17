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
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 日期时间精度
    /// </summary>
    [GuidAttribute("2f806e03-d44a-4b4b-bf5d-beb981ea26d2")] //036e802f4ad44b4bbf5dbeb981ea26d2
    public enum DateTimePrecise
    {
        /// <summary>
        /// 年
        /// </summary>
        Year = 10,
        /// <summary>
        /// 月
        /// </summary>
        Month = 20,
        /// <summary>
        /// 日
        /// </summary>
        Day = 30,
        /// <summary>
        /// 小时
        /// </summary>
        Hour = 40,
        /// <summary>
        /// 分钟
        /// </summary>
        Minute = 50,
        /// <summary>
        /// 秒
        /// </summary>
        Second = 60,
        /// <summary>
        /// 毫秒
        /// </summary>
        Millisecond = 70
    }
}
