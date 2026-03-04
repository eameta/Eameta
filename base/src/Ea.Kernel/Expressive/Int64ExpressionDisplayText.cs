using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int64ExpressionDisplayText: ExpressionDisplayText
    {
        private readonly long value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal Int64ExpressionDisplayText(long value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public long Value
        {
            get { return value; }
        }
    }
}
