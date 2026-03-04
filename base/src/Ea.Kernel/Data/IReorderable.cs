using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IReorderable
    {
        /// <summary>
        /// 移动位置
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool Move(int start, int count, int target);

        /// <summary>
        /// 重排
        /// </summary>
        /// <param name="originalPositions"></param>
        void Reorder(int[] originalPositions);
    }
}
