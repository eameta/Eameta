using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Json
{
    /// <summary>
    /// Json组装节点类型
    /// </summary>
    public enum JsonBuildingNodeType
    {
        /// <summary>
        /// 字典
        /// </summary>
        Dictionary,
        /// <summary>
        /// 数组
        /// </summary>
        Array,
        /// <summary>
        /// 值
        /// </summary>
        Value
    }
}
