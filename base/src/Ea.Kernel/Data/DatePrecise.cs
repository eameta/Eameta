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

namespace Ea.Data;

/// <summary>
/// 日期精度
/// </summary>
[GuidAttribute("a6daa203-50d5-4e3e-84f8-c317155666e6")] //03a2daa6d5503e4e84f8c317155666e6
public enum DatePrecise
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
    Day = 30
}
