using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DoubleExpressionDisplayText: ExpressionDisplayText
    {
        private readonly double value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal DoubleExpressionDisplayText(double value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public double Value
        {
            get { return value; }
        }
    }
}
