using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// 可使用矩阵式分配的对象应实现的接口
    /// </summary>
    public interface IBox
    {
        /// <summary>
        /// 列跨度
        /// </summary>
        int Colspan
        {
            get;
        }

        /// <summary>
        /// 行跨度
        /// </summary>
        int Rowspan
        {
            get;
        }

        /// <summary>
        /// 行控制方式
        /// </summary>
        BoxRowControlling RowControlling
        {
            get;
        }

        /// <summary>
        /// 是否必须位于首列
        /// </summary>
        bool FirstColumn
        {
            get;
        }

        /// <summary>
        /// 边缘位置类型（获取分配后的返回值来使用）
        /// </summary>
        BoxEdgePosition EdgePosition
        {
            get;
            set;
        }
    }
}
