using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// 盒子（方形物体）信息
    /// </summary>
    public sealed class BoxInformation
    {
        private readonly IBox diamond;
        private bool isRowStart;
        private bool isRowEnd;
        private int column;
        private int row;

        /// <summary>
        /// 盒子（方形物体）信息
        /// </summary>
        /// <param name="diamond"></param>
        internal BoxInformation(IBox diamond)
        {
            ArgumentValidation.CheckNull("diamond", diamond);
            this.diamond = diamond;
        }

        /// <summary>
        /// 是否是行开始
        /// </summary>
        public bool IsRowStart
        {
            get { return isRowStart; }
            internal set { isRowStart = value; }
        }

        /// <summary>
        /// 是否是行结束
        /// </summary>
        public bool IsRowEnd
        {
            get { return isRowEnd; }
            internal set { isRowEnd = value; }
        }

        /// <summary>
        /// 盒子（方形物体）
        /// </summary>
        public IBox Diamond
        {
            get { return diamond; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Column
        {
            get { return column; }
            internal set { column = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Row
        {
            get { return row; }
            internal set { row = value; }
        }
    }
}
