using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 数据变更类型
    /// </summary>
    [Flags]
    public enum DataAlterTypes
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 新增
        /// </summary>
        Add = 0x1,
        /// <summary>
        /// 修改
        /// </summary>
        Modify = 0x2,
        /// <summary>
        /// 删除
        /// </summary>
        Delete = 0x4
    }
}
