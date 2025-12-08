using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DateTimeExpressionDisplayText: ExpressionDisplayText
    {
        private readonly DateTime value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal DateTimeExpressionDisplayText(DateTime value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTime Value
        {
            get { return value; }
        }
    }
}
