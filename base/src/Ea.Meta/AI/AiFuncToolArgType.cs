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

namespace Ea.AI;

/// <summary>
/// 
/// </summary>
public enum AiFuncToolArgType
{
    /// <summary>
    /// 字符串
    /// </summary>
    String,
    /// <summary>
    /// 整数
    /// </summary>
    Int32,
    /// <summary>
    /// 64位整数
    /// </summary>
    Int64,
    /// <summary>
    /// 高精度数
    /// </summary>
    Decimal,
    /// <summary>
    /// 字符串数组
    /// </summary>
    ArrayString,
    /// <summary>
    /// 整数组
    /// </summary>
    ArrayInt32,
    /// <summary>
    /// 64位整数组
    /// </summary>
    ArrayInt64,
    /// <summary>
    /// 高精度数组
    /// </summary>
    ArrayDecimal
}
