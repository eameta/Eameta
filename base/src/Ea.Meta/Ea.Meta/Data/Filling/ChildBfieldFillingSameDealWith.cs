using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 重合数据处理方式
    /// </summary>
    public enum ChildBfieldFillingSameDealWith
    {
        /// <summary>
        /// 跳过（即不新增）
        /// </summary>
        Skip,
        /// <summary>
        /// 改写（即重新装填一次）
        /// </summary>
        Modify,
        /// <summary>
        /// 删除并新增（删除旧数据并加入新数据）
        /// </summary>
        DeleteAndAdd
    }
}
