using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UInt16ExpressionDisplayText: ExpressionDisplayText
    {
        private readonly ushort value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal UInt16ExpressionDisplayText(ushort value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public ushort Value
        {
            get { return value; }
        }
    }
}
