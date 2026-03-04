using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int16ExpressionDisplayText: ExpressionDisplayText
    {
        private readonly short value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal Int16ExpressionDisplayText(short value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public short Value
        {
            get { return value; }
        }
    }
}
