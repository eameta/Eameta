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
    /// 常用时间
    /// </summary>
    [GuidAttribute("30806e03-7042-40d1-b588-3fd423cf196c")] //036e80304270d140b5883fd423cf196c
    public enum UsualTime
    {
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 最小值（0时0分）
        /// </summary>
        Min,
        /// <summary>
        /// 中午之前（11点59分59秒）
        /// </summary>
        BeforeNoon,
        /// <summary>
        /// 中午（12点0分）
        /// </summary>
        Noon,
        /// <summary>
        /// 最大值（23点59分59秒）
        /// </summary>
        Max
    }
}
