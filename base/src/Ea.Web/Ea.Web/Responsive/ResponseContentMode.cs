using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 响应内容模式，可用于指明发生异常时的响应内容形式
    /// </summary>
    public enum ResponseContentMode
    {
        /// <summary>
        /// Html格式
        /// </summary>
        Html,
        /// <summary>
        /// Json格式
        /// </summary>
        Json,
        /// <summary>
        /// Api风格的Json格式
        /// </summary>
        ApiJson,
        /// <summary>
        /// Xml格式
        /// </summary>
        Xml,
        /// <summary>
        /// 二进制格式
        /// </summary>
        Binary
    }
}
