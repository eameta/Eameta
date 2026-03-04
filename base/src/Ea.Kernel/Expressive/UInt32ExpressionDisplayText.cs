using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UInt32ExpressionDisplayText: ExpressionDisplayText
    {
        private readonly uint value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal UInt32ExpressionDisplayText(uint value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public uint Value
        {
            get { return value; }
        }
    }
}
