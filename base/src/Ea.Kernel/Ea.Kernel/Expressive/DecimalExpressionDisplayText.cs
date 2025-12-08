using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DecimalExpressionDisplayText: ExpressionDisplayText
    {
        private readonly decimal value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal DecimalExpressionDisplayText(decimal value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public decimal Value
        {
            get { return value; }
        }
    }
}
