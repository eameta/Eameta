using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UInt64ExpressionDisplayText: ExpressionDisplayText
    {
        private readonly ulong value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal UInt64ExpressionDisplayText(ulong value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public ulong Value
        {
            get { return value; }
        }
    }
}
