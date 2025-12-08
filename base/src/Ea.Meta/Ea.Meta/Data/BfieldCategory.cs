using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 字段类型
    /// </summary>
    public enum BfieldCategory
    {
        /// <summary>
        /// 普通
        /// </summary>
        Normal,
        /// <summary>
        /// 引用
        /// </summary>
        Cite,
        /// <summary>
        /// 子表
        /// </summary>
        Child,
        /// <summary>
        /// 自动
        /// </summary>
        Auto,
        /// <summary>
        /// 文件
        /// </summary>
        File,
        /// <summary>
        /// 其它
        /// </summary>
        Other
    }
}
