using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 序列化方式
    /// </summary>
    public enum SerializingMethod
    {
        /// <summary>
        /// 简单方式
        /// </summary>
        Plain = 1,
        /// <summary>
        /// XML序列化
        /// </summary>
        Xml = 2,
        /// <summary>
        /// 二进制序列化
        /// </summary>
        Binary = 3,
        /// <summary>
        /// 其它方式
        /// </summary>
        Other = 99
    }
}
