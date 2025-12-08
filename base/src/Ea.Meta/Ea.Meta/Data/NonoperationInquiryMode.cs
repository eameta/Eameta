using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 无操作查询模式
    /// </summary>
    [Flags]
    public enum NonoperationInquiryMode
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 查询主键
        /// </summary>
        Id = 1,
        /// <summary>
        /// 查询标志
        /// </summary>
        Token = 2,
        /// <summary>
        /// 查询全部字段
        /// </summary>
        AllFields = 4,
        /// <summary>
        /// 批量查询
        /// </summary>
        Batch = 8
    }
}
