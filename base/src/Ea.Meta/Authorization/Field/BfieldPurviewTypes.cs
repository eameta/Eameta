using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization.Field
{
    /// <summary>
    /// 字段权限类型
    /// </summary>
    [Flags]
    public enum BfieldPurviewTypes
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 读
        /// </summary>
        Read = 0x1,
        /// <summary>
        /// 新增
        /// </summary>
        Add = 0x2,
        /// <summary>
        /// 修改
        /// </summary>
        Modify = 0x4,
        /// <summary>
        /// 写
        /// </summary>
        Write = 0x6,
        /// <summary>
        /// 读写
        /// </summary>
        All = Read | Write
    }
}
