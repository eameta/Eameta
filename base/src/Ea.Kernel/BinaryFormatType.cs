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
