using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FormatStringTokenSegment : FormatStringSegment
    {
        private readonly int index;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public FormatStringTokenSegment(int index)
        {
            this.index = index;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Index
        {
            get { return index; }
        }
    }
}
