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
    /// 二进制格式化格式
    /// </summary>
    public enum BinaryFormatType
    {
        /// <summary>
        /// 压缩Base32（小写）
        /// </summary>
        ZBase32,
        /// <summary>
        /// 16进制数（小写）
        /// </summary>
        Hex,
        /// <summary>
        /// 16进制数（大写）
        /// </summary>
        HexUpper,
        /// <summary>
        /// Base64格式
        /// </summary>
        Base64,
        /// <summary>
        /// Url安全的Base64格式
        /// </summary>
        Base64UrlSafe,
        /// <summary>
        /// Base32编码（小写）
        /// </summary>
        Base32,
        /// <summary>
        /// Base32编码且以0为填充字符（小写）（类淘宝）
        /// </summary>
        Base32Zero
    }
}
