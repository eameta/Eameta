using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public static class EncodingWithoutBom
    {
        /// <summary>
        /// 不带BOM的utf-8编码
        /// </summary>
        public static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
    }
}
