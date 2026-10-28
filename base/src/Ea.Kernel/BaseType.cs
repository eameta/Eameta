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

namespace Ea
{
    /// <summary>
    /// 基本类型（注意：SByte-UInt64为无符号数值，Byte-Double为有符号数值，分别按精度排序）
    /// </summary>
    public enum BaseType
    {
        Null,
        Boolean,
        Char,
        Comb,
        Date,
        DateTime,
        DateTimeOffset,
        Time,
        String,

        SByte,
        UInt16,
        UInt32,
        UInt64,

        Byte,
        Int16,
        Int32,
        Int64,
        Decimal,
        Single,
        Double,

        /// <summary>
        /// 数据全键
        /// </summary>
        DataKey,
        /// <summary>
        /// 其它类型
        /// </summary>
        Other
    }
}
