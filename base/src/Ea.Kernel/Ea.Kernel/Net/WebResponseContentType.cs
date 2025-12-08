using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net
{
    /// <summary>
    /// Web响应内容类型
    /// </summary>
    public enum WebResponseContentType
    {
        /// <summary>
        /// 纯文本
        /// </summary>
        Text,
        /// <summary>
        /// JSON
        /// </summary>
        Json,
        /// <summary>
        /// XML
        /// </summary>
        Xml,
        /// <summary>
        /// 二进制数据
        /// </summary>
        Binary
    }
}
