using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// 放置盒子时发生溢出异常（即空间不够放置该盒子）
    /// </summary>
    [Serializable]
    public class BoxAllocateOverflowException : EaException
    {
        private int actualColumnCount;
        private int requiredColumnCount;

        /// <summary>
        /// 放置盒子时发生溢出异常（即空间不够放置该盒子）
        /// </summary>
        /// <param name="actualColumnCount">实际列数</param>
        /// <param name="requiredColumnCount">需要列数</param>
        public BoxAllocateOverflowException(int actualColumnCount, int requiredColumnCount)
        {
            this.actualColumnCount = actualColumnCount;
            this.requiredColumnCount = requiredColumnCount;
        }

        /// <summary>
        /// 实际面板列数
        /// </summary>
        public int ActualColumnCount
        {
            get { return actualColumnCount; }
        }

        /// <summary>
        /// 需要的面板列数
        /// </summary>
        public int RequiredColumnCount
        {
            get { return requiredColumnCount; }
        }
    }
}