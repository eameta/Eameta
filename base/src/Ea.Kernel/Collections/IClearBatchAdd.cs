using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Collections
{
    /// <summary>
    /// 
    /// </summary>
    public interface IClearBatchAdd
    {
        /// <summary>
        /// 清空
        /// </summary>
        void Clear();

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="enumerable"></param>
        void BatchAdd(IEnumerable enumerable);
    }
}
